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
    using Web.IO.Domain.Models;
    using Web.IO.Domain.PDF;
    using static Light.Easy.Domain.Common.Constants;

    public class DownloadSignedPdfRequestConsumer : IConsumer<DownloadSignedPdfRequest>
    {
        private readonly ISignerService signerService;
        private readonly ILogger<DownloadSignedPdfRequestConsumer> logger;
        private readonly IPDFService pdfService;

        public DownloadSignedPdfRequestConsumer(ISignerService signerService, IPDFService pdfService,ILogger<DownloadSignedPdfRequestConsumer> logger)
        {
            this.signerService = signerService;
            this.logger = logger;
            this.pdfService = pdfService;
        }

        public async Task Consume(ConsumeContext<DownloadSignedPdfRequest> context)
        {
            try
            {
                var docs = (await this.signerService.Process(context.Message.ExternalOderId, context.Message.Ref)).ToList();

                var pdf = docs.FirstOrDefault(x => x.Type == EDocumentType.IdSignedContract);

                if (pdf == null)
                {
                    throw new EasyException(ErrorCodes.PdfSigner.DownloadCallMissingPdf);
                }

                var pdfCheckResponse = this.pdfService.DoesPdfContainsString(new PdfCheckRequest
                {
                    BrandToValidate = context.Message.Brand,
                    File = pdf.Content,
                });

                if (!pdfCheckResponse.DoesPdfContainsAllStrings)
                {
                    throw new EasyException(ErrorCodes.PdfSigner.InvalidPdf);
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
