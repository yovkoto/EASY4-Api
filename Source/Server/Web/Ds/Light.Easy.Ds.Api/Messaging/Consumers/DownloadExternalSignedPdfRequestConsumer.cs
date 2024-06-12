namespace Light.Easy.Ds.Api.Messaging.Consumers
{
    using Easy.Domain.Common.Enums;
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Ds.BusinessLogic.Abstractions;
    using Light.Easy.Ds.Domain.Messages;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Web.IO.Domain.PDF;
    using static Light.Easy.Domain.Common.Constants;

    public class DownloadExternalSignedPdfRequestConsumer : IConsumer<DownloadExternalSignedPdfRequest>
    {
        private readonly ISignerService signerService;
        private readonly ILogger<DownloadExternalSignedPdfRequestConsumer> logger;

        public DownloadExternalSignedPdfRequestConsumer(ISignerService signerService, ILogger<DownloadExternalSignedPdfRequestConsumer> logger)
        {
            this.signerService = signerService;
            this.logger = logger;
        }

        public async Task Consume(ConsumeContext<DownloadExternalSignedPdfRequest> context)
        {
            try
            {
                var docs = (await this.signerService.Process(context.Message.ExternalOderId, context.Message.Ref, context.Message.Brand)).ToList();

                var pdf = docs.FirstOrDefault(x => x.Type == EDocumentType.IdSignedContract);

                if (pdf == null)
                {
                    throw new EasyException(ErrorCodes.PdfSigner.DownloadCallMissingPdf);
                }

                await context.Publish<DownloadSignedPdfResponse>(new { context.Message.CorrelationId, Base64PdfSigned = pdf.Content, pdf.Name, context.Message.Ref });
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
