namespace Light.Easy.DigitalSigner.Api.Messaging.Consumers
{
    using Light.Easy.DigitalSigner.BusinessLogic.Abstractions;
    using Light.Easy.DigitalSigner.Domain.Messages;
    using MassTransit;
    using System.Threading.Tasks;

    public class DownloadSignedPdfRequestConsumer : IConsumer<DownloadSignedPdfRequest>
    {
        private readonly ISignerService signerService;

        public DownloadSignedPdfRequestConsumer(ISignerService signerService)
        {
            this.signerService = signerService;
        }

        public async Task Consume(ConsumeContext<DownloadSignedPdfRequest> context)
        {
            string base64PdfSigned = await this.signerService.DownloadSignedBase64Pdf(context.Message.ExternalOderId);
            await context.Publish<DownloadSignedPdfResponse>(new { context.Message.CorrelationId, Base64PdfSigned = base64PdfSigned, context.Message.Ref });
        }
    }
}
