namespace Light.Easy.DigitalSigner.Api.Messaging.Consumers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.DigitalSigner.BusinessLogic.Abstractions;
    using Light.Easy.DigitalSigner.Domain.Messages;
    using MassTransit;
    using Microsoft.Extensions.Logging;

    public class DownloadSignedPdfRequestConsumer : IConsumer<DownloadSignedPdfRequest>
    {
        private readonly ISignerService signerService;
        private readonly ILogger<DownloadSignedPdfRequestConsumer> logger;

        public DownloadSignedPdfRequestConsumer(ISignerService signerService, ILogger<DownloadSignedPdfRequestConsumer> logger)
        {
            this.signerService = signerService;
            this.logger = logger;
        }

        public async Task Consume(ConsumeContext<DownloadSignedPdfRequest> context)
        {
            try
            {
                string base64PdfSigned = await this.signerService.DownloadSignedBase64Pdf(context.Message.ExternalOderId);
                await context.Publish<DownloadSignedPdfResponse>(new { context.Message.CorrelationId, Base64PdfSigned = base64PdfSigned, context.Message.Ref });
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex.ToString());
                await Task.Delay(2_000); // allow for the log to be send to logstash -> elastic -> kibana
                throw;
            }
        }
    }
}
