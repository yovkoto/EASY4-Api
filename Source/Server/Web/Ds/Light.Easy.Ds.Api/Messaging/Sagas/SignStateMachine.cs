namespace Light.Easy.Ds.Api.Messaging.Sagas
{
    using System;
    using System.Net.Http;
    using System.Text;
    using Light.Easy.Ds.Domain.Dtos;
    using Light.Easy.Ds.Domain.Messages;
    using MassTransit;
    using MassTransit.Definition;
    using MassTransit.Saga;
    using Automatonymous;
    using GreenPipes;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

    public interface IExpiredSign
    {
        Guid CorrelationId { get; }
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
    }

    public sealed class SignStateMachineDefinition : SagaDefinition<SignState>
    {
        private const int ConcurrencyLimit = 20; // this can go up, depending upon the database capacity

        public SignStateMachineDefinition()
        {
        }

        protected override void ConfigureSaga(IReceiveEndpointConfigurator endpointConfigurator, ISagaConfigurator<SignState> sagaConfigurator)
        {
            endpointConfigurator.UseMessageRetry(r => r.Interval(5, 1000));
            endpointConfigurator.UseInMemoryOutbox();
            var partition = endpointConfigurator.CreatePartitioner(ConcurrencyLimit);
            //sagaConfigurator.Message<IValidateAddressResponse>(x => x.UsePartitioner(partition, m => m.Message.Index));
        }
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

            this.Event(() => this.DownloadSignedPdfResponseEvent, x => x.CorrelateById(x => x.Message.CorrelationId));

            this.Initially(
              this.When(this.SignStartRequestEvent).Then(x =>
              {
                  x.Instance.OrderId = x.Data.OrderId;
                  x.Instance.CallbackPostUrl = x.Data.Callback;

                  if (!x.TryGetPayload(out SagaConsumeContext<SignState, SignStartRequestMessage> payload))
                  {
                      throw new Exception("Unable to retrieve required payload for callback data.");
                  }

                  x.Instance.RequestId = payload.RequestId;
                  x.Instance.ResponseAddress = payload.ResponseAddress;
              }).TransitionTo(this.WaitForSigning));

            this.During(
                this.WaitForSigning,
                this.When(this.SignStartResponseEvent)
                .Schedule(this.SignCompletionTimeout, context => context.Init<IExpiredSign>(new { CorrelationId = context.CorrelationId }))
                .ThenAsync(async x =>
                {
                    this.logger.LogInformation($"Confirm initiate {x.Instance.ExternalOrderId} for order {x.Instance.OrderId}");

                    x.Instance.ExternalOrderId = x.Data.ExternalOrderId;

                    var endpoint = await x.GetSendEndpoint(x.Instance.ResponseAddress);

                    await endpoint.Send<SignStartResponse>(x.Data, r => r.RequestId = x.Instance.RequestId);
                }),
                this.When(this.SignCallbackEvent)
                    .Publish<SignState, ISignCallbackMessage, DownloadSignedPdfRequest>(x => new DownloadSignedPdfRequest() { CorrelationId = x.Instance.CorrelationId, ExternalOderId = x.Instance.ExternalOrderId, Ref = x.Instance.OrderId })
                    .TransitionTo(this.Signed));

            this.During(
                this.Signed,
                this.When(this.DownloadSignedPdfResponseEvent)
                .ThenAsync(async x =>
                {
                    // var signedPdf = await this.signerService.DownloadSignedBase64Pdf(x.Instance.ExternalOrderId);
                    using (var client = new HttpClient())
                    {
                        this.logger.LogInformation($"Sending callback to {x.Instance.CallbackPostUrl} for order {x.Instance.OrderId}");

                        var modelToSend = new { Pdf = await x.Data.Base64PdfSigned.Value, OrderId = x.Instance.OrderId };
                        var content = new StringContent(JsonConvert.SerializeObject(modelToSend), Encoding.UTF8, "application/json");
                        HttpResponseMessage response = await client.PostAsync(x.Instance.CallbackPostUrl, content);
                    }
                })
                .Finalize());

            this.DuringAny(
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

        public Schedule<SignState, IExpiredSign> SignCompletionTimeout { get; private set; }
    }
}
