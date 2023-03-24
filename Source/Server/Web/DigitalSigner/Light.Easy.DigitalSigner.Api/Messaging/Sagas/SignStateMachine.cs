namespace Light.Easy.DigitalSigner.Api.Messaging.Sagas
{
    using Automatonymous;
    using Light.Easy.DigitalSigner.BusinessLogic.Abstractions;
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
        public int CurrentState { get; set; }
        public string Ref { get; set; }
        public string CallbackPostUrl { get; set; }
        public Uri ResponseAddress { get; set; }
        public Guid? RequestId { get; set; }
        public string ExternalOrderId { get; internal set; }
    }

    public class SignStateMachine : MassTransitStateMachine<SignState>
    {
        private readonly ISignerService signerService;
        private readonly IQrCodeGeneratorService qrCodeService;

        public SignStateMachine(ISignerService signerService, IQrCodeGeneratorService qrCodeService)
        {
            this.signerService = signerService;
            this.qrCodeService = qrCodeService;

            InstanceState(x => x.CurrentState, WaitForSigning, Signed);

            Event(() => SignStartRequest, x => x.CorrelateBy(c => c.Ref, c => c.Message.OrderId));
            Event(() => SignCallbackEvent, x => x.CorrelateBy(c => c.Ref, c => c.Message.Ref));

            Initially(
              When(SignStartRequest).Then(x =>
              {
                  x.Instance.Ref = x.Data.OrderId;
                  x.Instance.CallbackPostUrl = x.Data.Callback;
              })
              .Then(x =>
              {
                  if (!x.TryGetPayload(out SagaConsumeContext<SignState, SignStartRequest> payload))
                  {
                      throw new Exception("Unable to retrieve required payload for callback data.");
                  }

                  x.Instance.RequestId = payload.RequestId;
                  x.Instance.ResponseAddress = payload.ResponseAddress;
              })
              .ThenAsync(async x =>
              {
                  string externalOrderId = await this.signerService.SendSignRequest(x.Data);

                  if (!string.IsNullOrEmpty(externalOrderId))
                  {
                      x.Instance.ExternalOrderId = externalOrderId;
                      var endpoint = await x.GetSendEndpoint(x.Instance.ResponseAddress);
                      await endpoint.Send<SignStartResponse>(new SignStartResponse()
                      {
                          QrCode = this.qrCodeService.GetQrCodeBase64(externalOrderId),
                          Status = 0
                      });
                  }
              })
              .TransitionTo(WaitForSigning));

            During(WaitForSigning,
                When(SignCallbackEvent).Then(x => { })
                .TransitionTo(Signed));

            During(Signed,
                When(Signed.Enter).Then(async x =>
                {
                    var signedPdf = await this.signerService.DownloadSignedBase64Pdf(x.Instance.ExternalOrderId);
                    using (var client = new HttpClient())
                    {
                        // var modelToSend = { Pdf }
                        // var content = new StringContent(System.Text.Json.JsonSerializer.Serialize(modelToSend), Encoding.UTF8, "application/json");
                        // HttpResponseMessage response = await client.PostAsync(x.Instance.CallbackPostUrl, content);
                    }
                    //var endpoint = await x.GetSendEndpoint(x.Instance.ResponseAddress);
                    //await endpoint.Send<SignStartResponse>(new
                    //{
                    //    Addresses = x.Instance.AddressResponses.Values
                    //}, r => r.RequestId = x.Instance.RequestId);
                })
                .Finalize());

            SetCompletedWhenFinalized();
        }

        public State WaitForSigning { get; private set; }
        public State Signed { get; private set; }

        public Event<SignStartRequest> SignStartRequest { get; private set; }
        public Event<ISignCallbackMessage> SignCallbackEvent { get; private set; }
    }
}
