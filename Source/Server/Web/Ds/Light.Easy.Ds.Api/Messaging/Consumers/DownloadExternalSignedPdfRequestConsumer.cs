namespace Light.Easy.Ds.Api.Messaging.Consumers
{
    using Easy.Domain.Common.Enums;
    using Ghostscript.NET.Processor;
    using Ghostscript.NET;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared.Error;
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
    using System.Reflection;
    using System.Threading.Tasks;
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
#if DEBUG
                var docs = (await this.signerService.Process("9992371154803E", context.Message.Ref, context.Message.Brand)).ToList();
#else
                var docs = (await this.signerService.Process(context.Message.ExternalOderId, context.Message.Ref, context.Message.Brand)).ToList();
#endif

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

                var currentDir = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
                var gsVersionInfo = new GhostscriptVersionInfo(currentDir + "/gsdll64.dll");

                this.logger.LogInformation($"Trying to access ghostScript dll at ${currentDir}");

                var tmpFilePath = Path.Combine(currentDir, "tmp.pdf");
                var tmpFileOutPath = Path.Combine(currentDir, "tmpOut.pdf");

                File.WriteAllBytes(tmpFilePath, bytes);

                using (var processor = new GhostscriptProcessor(gsVersionInfo, true))
                {
                    var switches = new List<string>
                        {
                            "-dNOPAUSE",
                            "-dBATCH",
                            "-dSAFER",
                            "-sDEVICE=pdfwrite",
                            "-dEmbedAllFonts=true",
                            "-dSubsetFonts=true",
                            "-dCompressFonts=true",
                            "-dCompatibilityLevel=1.4",
                            "-sOutputFile=" + tmpFileOutPath,
                            tmpFilePath
                        };
                    processor.StartProcessing(switches.ToArray(), null);
                }

                bytes = File.ReadAllBytes(tmpFileOutPath);
                File.Delete(tmpFilePath);
                File.Delete(tmpFileOutPath);
                pdfString = Convert.ToBase64String(bytes);

                var securityCheckFailed = false;

                if (context.Message.ShouldPerformSecurityCheck)
                {
                    using var httpClient = new HttpClient();

                    if (!httpClient.DefaultRequestHeaders.Contains(Security.Authorization))
                    {
                        httpClient.DefaultRequestHeaders.TryAddWithoutValidation(Security.Authorization, context.Message.DsSettings.AuthAttribute);
                    }

                    HttpResponseMessage response = await httpClient.GetAsync($"{context.Message.DsSettings.ExternalSignerUrl}/getIdentData/{context.Message.ExternalOderId}");

                    if (response.IsSuccessStatusCode)
                    {
                        string jsonResponseStr = await response.Content.ReadAsStringAsync();

                        var responseJson = JsonConvert.DeserializeObject<GetIdentDataResponse>(jsonResponseStr);

                        securityCheckFailed = responseJson.SecurityCheckFailed;

                        this.logger.LogInformation($"getIdentData: {jsonResponseStr}");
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
