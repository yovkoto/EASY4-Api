namespace Light.Easy.Web.IO.Api.Messaging.Consumers
{
    using Domain.PDF;
    using Easy.Domain.Shared.Error;
    using Easy.Domain.Shared.Messaging.Consumers;
    using Light.Easy.Web.IO.Domain.Models;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Threading.Tasks;

    public class PDFRequestConsumerDefinition : BaseConsumerDefinition<PDFRequestConsumer>
    {
        public PDFRequestConsumerDefinition()
            : base("get-pdf-request")
        {
        }
    }

    public class PDFRequestConsumer(IPDFService pdfService, ILogger<PdfCheckRequest> logger)
        : IConsumer<PdfCheckRequest>
    {
        private readonly ILogger logger = logger;

        public async Task Consume(ConsumeContext<PdfCheckRequest> context)
        {
            try
            {
                var pdfCheckRequest = context.Message;
                if (string.IsNullOrEmpty(pdfCheckRequest.File))
                {
                    this.logger.LogError("No file uploaded.");
                    throw new EasyException("No file uploaded.");
                }

                if (pdfCheckRequest.SearchStrings.Count is 0)
                {
                    this.logger.LogError("No search criteria");
                    throw new EasyException("No search criteria");
                }

                var pdfCheckResponse = pdfService.DoesPdfContainsString(pdfCheckRequest);

                await context.Publish(new PDFCheckResponse
                {
                    ContainsStrings = pdfCheckResponse.ContainsStrings,
                    DoesPdfContainsAllStrings = pdfCheckResponse.DoesPdfContainsAllStrings
                });
            }
            catch (Exception)
            {
                this.logger.LogError("Unable to validate pdf!");
                throw;
            }
        }
    }
}
