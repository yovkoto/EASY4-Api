namespace Light.Easy.DigitalSigner.Api.Messaging.Sagas
{
    using Automatonymous;
    using Light.Easy.DigitalSigner.Domain.Dtos;
    using Light.Easy.DigitalSigner.Domain.Messages;
    using MassTransit.Saga;
    using System;
    using System.Net.Http;
    using System.Text;

    public class SignState : SagaStateMachineInstance, ISagaVersion
    {
        public int Version { get; set; }
        public Guid CorrelationId { get; set; }
        public int CurrentState { get; set; }
        public string Ref { get; set; }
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

            Event(() => SignStartRequest, x => x.CorrelateBy(c => c.Ref, c => c.Message.OrderId));
            Event(() => SignStartResponse, x => x.CorrelateBy(c => c.Ref, c => c.Message.Ref));

            Event(() => SignCallbackEvent, x => x.CorrelateBy(c => c.Ref, c => c.Message.Ref));

            Event(() => DownloadSignedPdfResponseEvent, x => x.CorrelateBy(c => c.Ref, c => c.Message.Ref));

            Initially(
              When(SignStartRequest).Then(x =>
              {
                  x.Instance.Ref = x.Data.OrderId;
                  x.Instance.CallbackPostUrl = x.Data.Callback;
              }).TransitionTo(WaitForSigning));

            During(WaitForSigning,
                When(SignCallbackEvent)
                .Then(x =>
                {
                    x.Instance.ExternalOrderId = x.Data.ExternalOderId;
                })
                 .Publish<SignState, ISignCallbackMessage, DownloadSignedPdfRequest>(x => new DownloadSignedPdfRequest() { ExternalOderId = x.Data.ExternalOderId, Ref = x.Instance.Ref })
                .TransitionTo(Signed));

            During(Signed,
                When(DownloadSignedPdfResponseEvent)
                .ThenAsync(async x =>
                {
                    // var signedPdf = await this.signerService.DownloadSignedBase64Pdf(x.Instance.ExternalOrderId);
                    using (var client = new HttpClient())
                    {
                        var modelToSend = new { Pdf = x.Data.Base64PdfSigned, OrderId = x.Instance.Ref };
                        var content = new StringContent(System.Text.Json.JsonSerializer.Serialize(modelToSend), Encoding.UTF8, "application/json");
                        HttpResponseMessage response = await client.PostAsync(x.Instance.CallbackPostUrl, content);
                    }
                })
                .Finalize());

            SetCompletedWhenFinalized();
        }

        public State WaitForSigning { get; private set; }
        public State Signed { get; private set; }

        public Event<SignStartRequest> SignStartRequest { get; private set; }
        public Event<SignStartResponse> SignStartResponse { get; private set; }
        public Event<ISignCallbackMessage> SignCallbackEvent { get; private set; }
        public Event<DownloadSignedPdfResponse> DownloadSignedPdfResponseEvent { get; set; }
    }
}
