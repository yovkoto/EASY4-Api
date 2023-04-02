namespace Light.Easy.DigitalSigner.Api.Messaging.Sagas
{
    using Automatonymous;
    using Light.Easy.DigitalSigner.Domain.Dtos;
    using Light.Easy.DigitalSigner.Domain.Messages;
    using MassTransit;
    using MassTransit.Saga;
    using System;
    using System.Net.Http;
    using System.Text;

    public class SignState : SagaStateMachineInstance, ISagaVersion
    {
        public int Version { get; set; }
        public Guid CorrelationId { get; set; }
        public string OrderId { get; set; }
        public int CurrentState { get; set; }
        public string CallbackPostUrl { get; set; }
        public Uri ResponseAddress { get; set; }
        public Guid? RequestId { get; set; }
        public string ExternalOrderId { get; internal set; }
    }

    public class SignStateMachine : MassTransitStateMachine<SignState>
    {
        public SignStateMachine()
        {
            InstanceState(x => x.CurrentState, WaitForSigning, Signed);

            Event(() => SignStartRequestEvent, x => x.CorrelateById(c => c.CorrelationId, x => x.Message.CorrelationId));

            Event(() => SignStartResponseEvent, x => x.CorrelateById(c => c.CorrelationId, x => x.Message.CorrelationId));

            Event(() => SignCallbackEvent, x => x.CorrelateBy(c => c.OrderId, x => x.Message.Ref));

            Event(() => DownloadSignedPdfResponseEvent, x => x.CorrelateBy(c => c.OrderId, x => x.Message.Ref));

            Initially(
              When(SignStartRequestEvent).Then(x =>
              {
                  x.Instance.CorrelationId = x.Data.CorrelationId;
                  x.Instance.OrderId = x.Data.OrderId;
                  x.Instance.CallbackPostUrl = x.Data.Callback;

                  if (!x.TryGetPayload(out SagaConsumeContext<SignState, SignStartRequestMessage> payload))
                  {
                      throw new Exception("Unable to retrieve required payload for callback data.");
                  }
                  x.Instance.RequestId = payload.RequestId;
                  x.Instance.ResponseAddress = payload.ResponseAddress;
              }).TransitionTo(WaitForSigning));

            During(WaitForSigning,
                When(SignStartResponseEvent).ThenAsync(async x =>
                {
                    x.Instance.ExternalOrderId = x.Data.ExternalOrderId;

                    var endpoint = await x.GetSendEndpoint(x.Instance.ResponseAddress);
                    await endpoint.Send<SignStartResponse>(x.Data, r => r.RequestId = x.Instance.RequestId);
                }),
                When(SignCallbackEvent)
                .Publish<SignState, ISignCallbackMessage, DownloadSignedPdfRequest>(x => new DownloadSignedPdfRequest() { CorrelationId = x.Instance.CorrelationId, ExternalOderId = x.Instance.ExternalOrderId })
                .TransitionTo(Signed));

            During(Signed,
                When(DownloadSignedPdfResponseEvent)
                .ThenAsync(async x =>
                {
                    // var signedPdf = await this.signerService.DownloadSignedBase64Pdf(x.Instance.ExternalOrderId);
                    using (var client = new HttpClient())
                    {
                        var modelToSend = new { Pdf = await x.Data.Base64PdfSigned.Value, OrderId = x.Instance.OrderId };
                        var content = new StringContent(System.Text.Json.JsonSerializer.Serialize(modelToSend), Encoding.UTF8, "application/json");
                        HttpResponseMessage response = await client.PostAsync(x.Instance.CallbackPostUrl, content);
                    }
                })
                .Finalize());

            SetCompletedWhenFinalized();
        }

        public State WaitForSigning { get; private set; }
        public State Signed { get; private set; }

        public Event<SignStartRequestMessage> SignStartRequestEvent { get; private set; }
        public Event<SignStartResponse> SignStartResponseEvent { get; private set; }
        public Event<ISignCallbackMessage> SignCallbackEvent { get; private set; }
        public Event<DownloadSignedPdfResponse> DownloadSignedPdfResponseEvent { get; private set; }
    }
}
