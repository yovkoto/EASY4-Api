namespace Light.Easy.DigitalSigner.Api.Messaging.Consumers
{
    using Light.Easy.DigitalSigner.BusinessLogic.Abstractions;
    using Light.Easy.DigitalSigner.Domain.Dtos;
    using MassTransit;
    using System.Threading.Tasks;

    public class SignStartRequestConsumer : IConsumer<SignStartRequest>
    {
        private readonly ISignerService signerService;
        private readonly IQrCodeGeneratorService qrCodeService;

        public SignStartRequestConsumer(ISignerService signerService, IQrCodeGeneratorService qrCodeService)
        {
            this.signerService = signerService;
            this.qrCodeService = qrCodeService;
        }

        public async Task Consume(ConsumeContext<SignStartRequest> context)
        {
            var response = await this.signerService.SendSignRequest(context.Message);
            await context.Publish(new SignStartResponse()
            {
                CorrelationId = context.Message.CorrelationId,
                OrderId = context.Message.OrderId,
                ExternalOrderId = response.ExternalOrderId,
                QrCode = this.qrCodeService.GetQrCodeBase64(response.ExternalOrderId),
                Status = 0
            });
        }
    }
}
