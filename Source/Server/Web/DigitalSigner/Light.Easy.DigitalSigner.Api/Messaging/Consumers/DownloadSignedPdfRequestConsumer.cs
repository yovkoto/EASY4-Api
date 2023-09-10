namespace Light.Easy.DigitalSigner.Api.Messaging.Consumers
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.DigitalSigner.BusinessLogic.Abstractions;
    using Light.Easy.DigitalSigner.Domain.Messages;
    using Light.Easy.Domain.Shared.Error;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using static Light.Easy.Domain.Common.Constants;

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
                var docs = (await this.signerService.Process(context.Message.ExternalOderId, context.Message.Ref)).ToList();

                var pdf = docs.Where(x => x.Type == Easy.Domain.Common.Enums.EDocumentType.IdSignedContract).FirstOrDefault();

                if (pdf == null)
                {
                    throw new EasyException(ErrorCodes.PdfSigner.DownloadCallMissingPdf);
                }

                await context.Publish<DownloadSignedPdfResponse>(new { context.Message.CorrelationId, Base64PdfSigned = pdf.Content, context.Message.Ref });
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
