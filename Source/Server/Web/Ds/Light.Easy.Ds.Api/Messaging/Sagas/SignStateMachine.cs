namespace Light.Easy.Ds.Api.Messaging.Sagas
{
    using System;
    using System.Net.Http;
    using System.Text;
    using Automatonymous;
    using Light.Easy.Ds.Domain.Dtos;
    using Light.Easy.Ds.Domain.Messages;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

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

        public Guid? ExpireTokenId { get; set; }

        public string ExternalOrderId { get; internal set; }

        public string Brand { get; set; }
    }

    public class StatusCheckResponse
    {
        public int State { get; set; }
    }

    public class SignStateMachine : MassTransitStateMachine<SignState>
    {
        private readonly ILogger logger;

        public SignStateMachine(ILogger<SignStateMachine> logger)
        {
            this.logger = logger;

            this.InstanceState(x => x.CurrentState, this.WaitForSigning, this.Signed);

            this.Schedule(() => this.SignCompletionTimeout, instance => instance.ExpireTokenId, s =>
            {
                s.Delay = TimeSpan.FromHours(1);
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

            this.Event(() => this.DownloadSignedPdfResponseEvent, x => x.CorrelateById(x => x.Message.CorrelationId));

            this.Initially(
              this.When(this.SignStartRequestEvent).Then(x =>
              {
                  x.Saga.OrderId = x.Message.OrderId;
                  x.Saga.CallbackPostUrl = x.Message.Callback;
                  x.Saga.Brand = x.Message.Brand;

                  if (!x.TryGetPayload(out SagaConsumeContext<SignState, SignStartRequestMessage> payload))
                  {
                      throw new Exception("Unable to retrieve required payload for callback data.");
                  }

                  x.Saga.RequestId = payload.RequestId;
                  x.Saga.ResponseAddress = payload.ResponseAddress;
              }).TransitionTo(this.WaitForSigning));

            this.During(
                this.WaitForSigning,
                this.When(this.SignStartResponseEvent)
                .Schedule(this.SignCompletionTimeout, context => context.Init<IExpiredSign>(new { CorrelationId = context.CorrelationId }))
                .ThenAsync(async x =>
                {
                    this.logger.LogInformation($"Confirm initiate {x.Saga.ExternalOrderId} for order {x.Saga.OrderId}");

                    x.Saga.ExternalOrderId = x.Message.ExternalOrderId;

                    var endpoint = await x.GetSendEndpoint(x.Saga.ResponseAddress);

                    await endpoint.Send<SignStartResponse>(x.Message, r => r.RequestId = x.Saga.RequestId);
                }),
                this.When(this.SignCallbackEvent)
                    .Publish(x => new DownloadSignedPdfRequest
                    {
                        CorrelationId = x.Saga.CorrelationId, 
                        ExternalOderId = x.Saga.ExternalOrderId, 
                        Ref = x.Saga.OrderId,
                        Brand = x.Saga.Brand
                    })
                    .TransitionTo(this.Signed));

            this.During(
                this.Signed,
                this.When(this.DownloadSignedPdfResponseEvent)
                .ThenAsync(async x =>
                {
                    // var signedPdf = await this.signerService.DownloadSignedBase64Pdf(x.Saga.ExternalOrderId);
                    using var client = new HttpClient();
                    this.logger.LogInformation($"Sending callback to {x.Saga.CallbackPostUrl} for order {x.Saga.OrderId}");

                    var modelToSend = new { Pdf = await x.Message.Base64PdfSigned.Value, OrderId = x.Saga.OrderId };
                    var content = new StringContent(JsonConvert.SerializeObject(modelToSend), Encoding.UTF8, "application/json");
                    HttpResponseMessage response = await client.PostAsync(x.Saga.CallbackPostUrl, content);
                }),
                this.When(this.SignCallbackEvent)
                .ThenAsync(async x =>
                {
                    this.logger.LogInformation($"Confirm initiate {x.Saga.ExternalOrderId} for order {x.Saga.OrderId}");

                    var endpoint = await x.GetSendEndpoint(x.Saga.ResponseAddress);

                    await endpoint.Send<SignStartResponse>(x.Message, r => r.RequestId = x.Saga.RequestId);
                })
                .TransitionTo(this.WaitForSigning)
                .Finalize());

            this.DuringAny(
                this.When(this.StatusCheckRequested).Respond(x => new StatusCheckResponse() { State = x.Instance.CurrentState }),
                this.When(this.SignCompletionTimeout.Received)
                .Finalize());

            this.SetCompletedWhenFinalized();
        }

        public State WaitForSigning { get; private set; }

        public State Signed { get; private set; }

        public Event<SignStartRequestMessage> SignStartRequestEvent { get; private set; }

        public Event<SignStartResponse> SignStartResponseEvent { get; private set; }

        public Event<ISignCallbackMessage> SignCallbackEvent { get; private set; }

        public Event<DownloadSignedPdfResponse> DownloadSignedPdfResponseEvent { get; private set; }

        public Event<ICheckState> StatusCheckRequested { get; private set; }

        // public Request<OrderState, ValidateOrder, OrderValidated> ValidateOrder { get; private set; } = null!;
        public Schedule<SignState, IExpiredSign> SignCompletionTimeout { get; private set; }

    }
}