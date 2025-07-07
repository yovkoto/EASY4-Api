namespace Light.Easy.Ds.Api.Messaging.Consumers
{
    using Easy.Domain.Common.Enums;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Log;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Ds.BusinessLogic;
    using Light.Easy.Ds.BusinessLogic.Abstractions;
    using Light.Easy.Ds.Domain.Messages;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using PdfSharp.Drawing;
    using PdfSharp.Pdf;
    using PdfSharp.Pdf.IO;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net.Http;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class DownloadExternalSignedPdfRequestConsumer : IConsumer<DownloadExternalSignedPdfRequest>
    {
        private readonly ISignerService signerService;
        private readonly ILogger<DownloadExternalSignedPdfRequestConsumer> logger;
        private readonly IBrandApiService api;
        private readonly IDigitalSignArchiveRepository repo;

        public DownloadExternalSignedPdfRequestConsumer(
            ISignerService signerService,
            ILogger<DownloadExternalSignedPdfRequestConsumer> logger,
            IBrandApiService api,
            IDigitalSignArchiveRepository repo)
        {
            this.signerService = signerService;
            this.logger = logger;
            this.api = api;
            this.repo = repo;
        }

        public async Task Consume(ConsumeContext<DownloadExternalSignedPdfRequest> context)
        {
            try
            {
                // in the first step let set the callback date
                var entity = await this.repo.ModifyAsync(Guid.Parse(context.Message.Ref), context.Message.ExternalOderId, (d) =>
                {
                    d.CallbackDate = DateTime.Now;
                });

                // order is no more active, to prevent double work just return.
                if (!entity.IsActive.HasValue || !entity.IsActive.Value)
                {
                    return;
                }

                var docs = (await this.signerService.Process(context.Message.ExternalOderId, context.Message.Ref, context.Message.Brand)).ToList();

                var pdfs = docs.Where(x => x.Type == EDocumentType.IdSignedContract).ToList();

                if (pdfs == null || !pdfs.Any())
                {
                    throw new EasyException(ErrorCodes.PdfSigner.DownloadCallMissingPdf);
                }

                byte[] bytes;
                List<PdfDocument> documents = new List<PdfDocument>();
                foreach (var pdf in pdfs)
                {
                    bytes = Convert.FromBase64String(pdf.Content);
                    documents.Add(PdfReader.Open(new MemoryStream(bytes), PdfDocumentOpenMode.Import));
                }

                string pdfString;
                using PdfDocument outPdf = new PdfDocument();

                for (int i = 1; i <= documents.Count; i++)
                {
                    foreach (PdfPage page in documents[i - 1].Pages)
                    {
                        outPdf.AddPage(page);
                    }
                }

                using MemoryStream stream = new MemoryStream();

                outPdf.Save(stream, false);

                bytes = stream.ToArray();

                pdfString = Convert.ToBase64String(bytes);

                var securityCheckFailed = false;

                if (context.Message.ShouldPerformSecurityCheck)
                {
                    var response = await this.api.RunLogAsync(new Easy.Domain.Common.Utils.NetRequest()
                    {
                        Url = $"{context.Message.DsSettings.ExternalSignerUrl}/getIdentData/{context.Message.ExternalOderId}",
                        Method = HttpMethod.Get,
                        Headers = new Dictionary<string, string>() {
                            { Security.Authorization, context.Message.DsSettings.AuthAttribute }
                        }
                    });

                    if (response.IsSuccessStatusCode)
                    {
                        var responseJson = JsonConvert.DeserializeObject<GetIdentDataResponse>(response.Raw);

                        securityCheckFailed = responseJson.SecurityCheckFailed;

                        this.logger.Information($"getIdentData: {response.Raw}", SignerService.GetLogContext(context.Message.Ref));

                        await this.repo.ModifyAsync(Guid.Parse(context.Message.Ref), context.Message.ExternalOderId, (d) =>
                        {
                            d.Ident = response.Raw;
                        });
                    }
                    else
                    {
                        securityCheckFailed = true;
                    }
                }

                await context.Publish<DownloadSignedPdfResponse>(new
                {
                    context.Message.CorrelationId,
                    Base64PdfSigned = pdfString,
                    Name = $"{Defaults.UniqueDateTime}-{context.Message.Brand}-signed.pdf",
                    context.Message.Ref,
                    SecurityCheckFailed = securityCheckFailed
                });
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
