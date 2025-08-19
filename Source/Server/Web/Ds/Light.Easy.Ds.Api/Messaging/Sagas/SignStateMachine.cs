namespace Light.Easy.Ds.Api.Messaging.Sagas
{
    using System;
    using System.Net.Http;
    using System.Text;
    using System.Threading.Tasks;
    using Automatonymous;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Ds.Api.Messaging.Consumers;
    using Light.Easy.Ds.BusinessLogic;
    using Light.Easy.Ds.Domain.Dtos;
    using Light.Easy.Ds.Domain.Messages;
    using Light.Easy.Ds.Domain.Model;
    using Light.Easy.Ds.Domain.Settings;
    using Light.Easy.Domain.Common.Log;
    using MassTransit;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using System;
    using System.Net.Http;
    using System.Text;

    public interface IExpiredSign
    {
        Guid CorrelationId { get; }
    }

    public interface ICheckState
    {
        public string OrderId { get; set; }
    }

    public class SignState : SagaStateMachineInstance, ISagaVersion
    {
        public int Version { get; set; }

        public Guid CorrelationId { get; set; }

        public string OrderId { get; set; }

        public int CurrentState { get; set; }

        public string CallbackPostUrl { get; set; }

        public Uri ResponseAddress { get; set; }

        public Guid? RequestId { get; set; }

        public Uri ResponseAddressForPdfDownload { get; set; }

        public Guid? RequestIdForPdfDownload { get; set; }

        public Guid? ExpireTokenId { get; set; }

        public string ExternalOrderId { get; internal set; }

        public string Brand { get; set; }

        public string PdfFileName { get; internal set; }

        public byte[] PdfBytes { get; internal set; }

        public object PdfContentType { get; internal set; }

        public DsSettings DsSettings { get; internal set; }

        public bool ShouldPerformSecurityCheck { get; internal set; }
    }

    public class StatusCheckResponse
    {
        public int State { get; set; }
    }

    public class SignStateMachine : MassTransitStateMachine<SignState>
    {
        private readonly ILogger<SignStateMachine> logger;
        private ICallbackService _callbackService;
        private readonly IServiceProvider provider;

        public SignStateMachine(
            ILogger<SignStateMachine> logger,
            IServiceProvider provider)
        {
            this.logger = logger;
            this.provider = provider;

            this.InstanceState(x => x.CurrentState, this.WaitForOnFinalCallback, this.CallbackReceived);

            this.Schedule(() => this.SignCompletionTimeout, instance => instance.ExpireTokenId, s =>
            {
                s.Delay = TimeSpan.FromDays(31);
                s.Received = r => r.CorrelateById(context => context.Message.CorrelationId);
            });

            this.Event(() => this.SignStartRequestEvent, x => x.CorrelateById(c => c.Message.CorrelationId).SelectId(c => NewId.NextGuid()));

            this.Event(() => this.SignStartResponseEvent, x => x.CorrelateBy(c => c.OrderId, x => x.Message.OrderId));

            this.Event(() => this.SignCallbackEvent, x => x.CorrelateBy(c => c.OrderId, x => x.Message.Ref));

            this.Event(() => this.StatusCheckRequested, x =>
            {
                x.ReadOnly = true;
                x.CorrelateBy(c => c.OrderId, x => x.Message.OrderId);

                x.OnMissingInstance(m =>
                {
                    return m.ExecuteAsync(x => x.RespondAsync<StatusCheckResponse>(new { State = -1 }));
                });
            });

            this.Event(() => this.SignedPdfRequested, x =>
            {
                x.CorrelateBy(c => c.OrderId, x => x.Message.OrderId);

                x.OnMissingInstance(m =>
                {
                    return m.Fault();
                });
            });

            this.Event(() => this.DownloadSignedPdfResponseEvent, x => x.CorrelateById(x => x.Message.CorrelationId));

            this.Initially(
              this.When(this.SignStartRequestEvent).Then(x =>
              {
                  x.Saga.OrderId = x.Message.OrderId;
                  x.Saga.CallbackPostUrl = x.Message.Callback;
                  x.Saga.Brand = x.Message.Brand;
                  x.Saga.PdfFileName = null;
                  x.Saga.ShouldPerformSecurityCheck = x.Message.ShouldPerformSecurityCheck;
                  x.Saga.DsSettings = x.Message.DsSettings;

                  if (!x.TryGetPayload(out SagaConsumeContext<SignState, SignStartRequestMessage> payload))
                  {
                      throw new Exception("Unable to retrieve required payload for callback data.");
                  }

                  x.Saga.RequestId = payload.RequestId;
                  x.Saga.ResponseAddress = payload.ResponseAddress;
              }).TransitionTo(this.WaitForOnFinalCallback));

            this.During(
                this.WaitForOnFinalCallback,
                this.When(this.SignStartResponseEvent)
                .Schedule(this.SignCompletionTimeout, context => context.Init<IExpiredSign>(new { CorrelationId = context.CorrelationId }))
                    .ThenAsync(async x =>
                    {
                        this.logger.Information($"Confirm initiate {x.Saga.ExternalOrderId} for order {x.Saga.OrderId}", SignerService.GetLogContext(x.Saga.OrderId));

                        x.Saga.ExternalOrderId = x.Message.ExternalOrderId;

                        var endpoint = await x.GetSendEndpoint(x.Saga.ResponseAddress);

                        await endpoint.Send<SignStartResponse>(x.Message, r => r.RequestId = x.Saga.RequestId);
                    }),
                this.When(this.SignStartResponseEvent)
                    .Then(x =>
                    {
                        // this case will ocure if the user makes changes to the order itself => do nothing - request was resent to remote-system in the controller.
                        this.logger.Information($"Restart signgin {x.Saga.ExternalOrderId} for order {x.Saga.OrderId} in state {nameof(this.WaitForOnFinalCallback)}", SignerService.GetLogContext(x.Saga.OrderId));
                    }),
                this.When(this.SignCallbackEvent)
                    .Publish(x => new DownloadExternalSignedPdfRequest
                    {
                        CorrelationId = x.Saga.CorrelationId,
                        ExternalOderId = x.Saga.ExternalOrderId,
                        Ref = x.Saga.OrderId,
                        Brand = x.Saga.Brand,
                        ShouldPerformSecurityCheck = x.Saga.ShouldPerformSecurityCheck,
                        DsSettings = x.Saga.DsSettings,
                    })
                .TransitionTo(this.CallbackReceived));

            this.During(
                this.CallbackReceived,
                this.When(this.DownloadSignedPdfResponseEvent)
                  .ThenAsync(async x =>
                  {
                      x.Saga.PdfFileName = x.Message.Name;

                      this.logger.Information($"Sending callback to {x.Saga.CallbackPostUrl} for order {x.Saga.OrderId}", SignerService.GetLogContext(x.Saga.OrderId));

                      x.Saga.PdfFileName = x.Message.Name;

                      using var client = new HttpClient();

                      var modelToSend = new { Pdf = await x.Message.Base64PdfSigned.Value, x.Saga.OrderId, x.Message.SecurityCheckFailed };

                      var content = new StringContent(JsonConvert.SerializeObject(modelToSend), Encoding.UTF8, "application/json");

                      HttpResponseMessage response = await client.PostAsync(x.Saga.CallbackPostUrl, content);

                      //await this.CallbackService.Deliver(new DsCallbackModel() {
                      //    CallbackUrl = x.Saga.CallbackPostUrl,
                      //    Pdf = await x.Message.Base64PdfSigned.Value,
                      //    OrderId = x.Saga.OrderId,
                      //    SecurityCheckFailed = x.Message.SecurityCheckFailed
                      //});
                  }),
                this.When(this.SignCallbackEvent)
                    .Publish(x => new DownloadExternalSignedPdfRequest
                    {
                        CorrelationId = x.Saga.CorrelationId,
                        ExternalOderId = x.Saga.ExternalOrderId,
                        Ref = x.Saga.OrderId,
                        Brand = x.Saga.Brand
                    }),
                this.When(this.SignStartResponseEvent)
                    .Then(x =>
                    {
                        // this case will ocure if the user makes changes to the order itself => do nothing - request was resent to remote-system in the controller.
                        this.logger.Information($"Restart signgin {x.Saga.ExternalOrderId} for order {x.Saga.OrderId} in state {nameof(this.CallbackReceived)}", SignerService.GetLogContext(x.Saga.OrderId));
                    })
                .TransitionTo(this.WaitForOnFinalCallback));

            this.DuringAny(
                this.When(this.StatusCheckRequested)
                    .Respond(x => new StatusCheckResponse() { State = x.Saga.CurrentState }),
                this.When(this.SignCompletionTimeout.Received).Then(x =>
                {
                    this.logger.Warning($"Sign state machine expired: {x.Saga.OrderId}", SignerService.GetLogContext(x.Saga.OrderId));
                })
                    .Finalize(),
                this.When(this.SignedPdfRequested)
                    .Activity(c => c.OfType<DownloadSignedPdfActivity>())
                    .RespondAsync(async x => await x.Init<IDownloadSignedPdfResponse>(new { Name = x.Saga.PdfFileName, ContentType = x.Saga.PdfContentType, Data = x.Saga.PdfBytes })));

            this.SetCompletedWhenFinalized();
        }

        /// <summary>
        /// Indicates a state after initiate is triggered e.g. we wait for the callback from remote.
        /// </summary>
        public State WaitForOnFinalCallback { get; private set; }

        /// <summary>
        /// Indicates a state after a callback from remote is received.
        /// </summary>
        public State CallbackReceived { get; private set; }

        public Event<SignStartRequestMessage> SignStartRequestEvent { get; private set; }

        public Event<SignStartResponse> SignStartResponseEvent { get; private set; }

        public Event<ISignCallbackMessage> SignCallbackEvent { get; private set; }

        public Event<DownloadSignedPdfResponse> DownloadSignedPdfResponseEvent { get; private set; }

        public Event<ICheckState> StatusCheckRequested { get; private set; }

        public Event<IDownloadSignedPdfRequest> SignedPdfRequested { get; private set; }

        // public Request<OrderState, ValidateOrder, OrderValidated> ValidateOrder { get; private set; } = null!;
        public Schedule<SignState, IExpiredSign> SignCompletionTimeout { get; private set; }

        private ICallbackService CallbackService
        {
            get
            {
                if (this._callbackService == null)
                {
                    using var scope = this.provider.CreateScope();

                    this._callbackService = scope.ServiceProvider.GetRequiredService<ICallbackService>();
                }

                return this._callbackService;
            }
        }
    }
}