namespace Light.Easy.Epos.BusinessLogic
{
    using ICSharpCode.SharpZipLib.Zip;
    //using Ionic.Zip;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain;
    using Light.Easy.Epos.Domain.Configuration;
    using Light.Easy.Essentials.Epos.BusinessLogic.Extensions;
    using Light.Easy.Essentials.Epos.Domain.Web;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml.Linq;

    public class EposClientService : IEposClientService
    {
        private const string Boundary = "----<!>--<!--<!--</?>";
        private const string BoundaryHeaderValue = "--<!>--<!--<!--</?>";
        private const int BufferSize = 2048;
        private const string ResponseRequestFileName = "ResponseRequest.xml";
        private const string ResponseRequest = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<Abholen xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""DEU_RESPONSE_REQUEST_2011_001.xsd"">
  <Antworten>
    <Auftragsbearbeitungsstatus>auch teilweise bearbeitete Aufträge</Auftragsbearbeitungsstatus>
    <Antwortsendestatus>nur noch nicht gesendete Antworten</Antwortsendestatus>
    <MaximaleAnzahlAntworten>100</MaximaleAnzahlAntworten>
  </Antworten>
</Abholen>";

        private const string AckFileName = "AcknowledeXmlFile";
        private const string AckRequest = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<Auftraege xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""DEU_ANTWORTBESTAETIGUNG_001_2004.xsd"">
</Auftraege>";

        private const int HttpTimeoutSecs = 10;

        private static readonly string EposServerStatus = "eposServerStatus";

        private readonly EposContext eposContext;

        private readonly EposSettings settings;

        private readonly ILogger<EposClientService> logger;

        public EposClientService(
            IOptionsMonitor<EposSettings> settings,
            ILogger<EposClientService> logger,
            EposContext eposContext)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            this.settings = settings.CurrentValue;
            this.logger = logger;
            this.eposContext = eposContext;
        }

        public async Task<EposResponse<Stream>> SendAsync(EposFile file)
        {
            this.logger.LogDebug("Send async: " + JsonConvert.SerializeObject(file));

            Stream process = new MemoryStream(Defaults.DefaultEncoding.GetBytes(file.Content));

            HttpResponseMessage res = null;

            try
            {
                res = await this.MakeRequestInternal(process, file.Filename);

                await this.TrackStatusAsync(res, file);
            }
            catch (Exception e)
            {
                this.logger.LogError(e.ToString());

                await this.TrackStatusAsync(res, file);
            }

            if (res != null && res.IsSuccessStatusCode)
            {
                this.logger.LogDebug("Send async response: " + res.IsSuccessStatusCode);

                if (this.HasContent(res))
                {
                    var data = await res.Content.ReadAsStreamAsync();

                    var r = new EposResponse<Stream>()
                    {
                        IsPdf = this.IsPdf(res.Headers),
                        EposServerStatus = int.Parse(this.GetFirstHeaderValue(res.Headers, EposClientService.EposServerStatus)),
                        Xml = data
                    };

                    await this.ProcessAnswer(r, false);

                    return r;
                }
            }

            return null;
        }

        public async Task<EposResponse<Stream>> CheckForResponse()
        {
            var bytes = Encoding.UTF8.GetBytes(ResponseRequest);

            var ms = new MemoryStream(bytes);

            var res = await this.MakeRequestInternal(ms, ResponseRequestFileName);

            if (res.IsSuccessStatusCode)
            {
                if (this.HasContent(res))
                {
                    return new EposResponse<Stream>()
                    {
                        IsPdf = this.IsPdf(res.Headers),
                        Xml = await res.Content.ReadAsStreamAsync(),
                        EposServerStatus = int.Parse(this.GetFirstHeaderValue(res.Headers, EposClientService.EposServerStatus))
                    };
                }
            }
            else
            {
                using HttpContent content = res.Content;

                var json = content.ReadAsStringAsync().GetAwaiter().GetResult();

                this.logger.LogInformation("Epos call faulted: " + json);
            }

            return null;
        }

        public async Task AckResponses(IEnumerable<string> responseIds)
        {
            if (responseIds != null)
            {
                var doc = XDocument.Parse(AckRequest, LoadOptions.PreserveWhitespace);

                var root = doc.Root;

                var answerEl = new XElement("Antwortbestaetigung");

                foreach (string respId in responseIds)
                {
                    answerEl.Add(new XElement("AntwortId", respId));
                }

                root.Add(answerEl);

                string rawXml = doc.ToString();
                rawXml = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" + rawXml;

                Stream stream = new MemoryStream(Encoding.UTF8.GetBytes(rawXml));

                // Rewind the stream ready to read from it elsewhere
                stream.Position = 0;

                var resp = await this.MakeRequestInternal(stream, AckFileName);
            }
        }

        /// <summary>
        /// Will process the delivered XML stream and forward responses to bridge.
        /// </summary>
        /// <param name="res">The stream containing the xml/pdf.</param>
        /// <param name="withAck">Ack request are used if true.</param>
        /// <returns><see cref="Task"/>.</returns>
        public async Task ProcessAnswer(
            EposResponse<Stream> res,
            bool withAck)
        {
            List<string> respIds = new List<string>();

            var doc = XDocument.Load(res.Xml);

            if (false && this.settings.StoreArchive)
            {
                await this.BackupResponse(doc, res.IsPdf);
            }

            var responses = doc.ChunkDocument();

            for (int i = 0, j = 0; i < responses.Count; i++)
            {
                try
                {
                    var xmlItem = responses[i];

                    string orderId = xmlItem.GetOrderIdFromDocument();

                    if (orderId != null)
                    {
                        bool hasError = res.EposServerStatus != 0;

                        if (res.IsPdf)
                        {
                            var pdfBytes = xmlItem.ExtractPdfFromXmlResponse();

                            await this.DeliverResponse(hasError, true, $"{orderId}{Easy.Domain.Common.Constants.FileExtension.DotPdf}", pdfBytes, orderId);
                        }

                        MemoryStream ms = new MemoryStream();

                        xmlItem.Save(ms);

                        ms.Seek(0, SeekOrigin.Begin);

                        int index = res.IsPdf || responses.Count == 1 ? int.MinValue : i + j++;

                        string filename = this.GetFilename(hasError, orderId, index);

                        this.logger.LogInformation($"Response from epos: IsPdf: {res.IsPdf}, HasError: {hasError}, InputFileName: 'None', {{OrderId}} {{FileName}} {{Xml}}", orderId, filename, doc.ToString().Length);

                        var bytes = ms.ToArray();

                        await this.DeliverResponse(hasError, false, filename, bytes, orderId);
                    }

                    string respId = xmlItem.GetResponseIdFromDocument();

                    if (respId != null)
                    {
                        respIds.Add(respId);
                    }
                }
                catch (Exception e)
                {
                    this.logger.LogError(e.ToDetailedString());
                }
            }

            if (withAck && respIds.Count > 0)
            {
                await this.AckResponses(respIds);

                this.logger.LogInformation($"AckResponses: {string.Join(Defaults.DefaultListSeparator, respIds)}");
            }
        }

        private async Task BackupResponse(XDocument doc, bool ispdf)
        {
            try
            {
                string orderId = doc.GetOrderIdFromDocument();

                string filename = ispdf ? $"{orderId}{Light.Easy.Domain.Common.Constants.FileExtension.DotPdf}" : $"epos-{DateTime.Now.ToString(Defaults.EposOrderDateTime)}.{this.eposContext.Client.Id}.xml";

                var model = new
                {
                    Data = ispdf ? doc.ExtractPdfFromXmlResponse() : this.ExtractContent(doc),
                    Name = filename,
                    ContainerName = ispdf ? Core.Storage.Azure.Domain.Constants.BlobContainerNames.Contracts : Core.Storage.Azure.Domain.Constants.BlobContainerNames.EposOutput,
                    ContentType = ispdf ? Easy.Domain.Common.Constants.HttpContentType.ApplicationPdf : Easy.Domain.Common.Constants.HttpContentType.ApplicationXML
                };

                await this.eposContext.Archive(model);
            }
            catch (Exception e)
            {
                this.logger.LogError(e.ToDetailedString());
            }
        }

        private byte[] ExtractContent(XDocument doc)
        {
            MemoryStream ms = new MemoryStream();

            doc.Save(ms);

            ms.Seek(0, SeekOrigin.Begin);

            return ms.ToArray();
        }

        private async Task<HttpResponseMessage> MakeRequestInternal(Stream xmlStream, string fileName)
        {
            fileName ??= Guid.NewGuid().ToString() + Easy.Domain.Common.Constants.FileExtension.DotXml;

            if (!fileName.EndsWith(Easy.Domain.Common.Constants.FileExtension.DotXml))
            {
                fileName += Easy.Domain.Common.Constants.FileExtension.DotXml;
            }

            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback =
                (httpRequestMessage, cert, cetChain, policyErrors) =>
                {
                    if (httpRequestMessage.RequestUri.DnsSafeHost == "139.7.254.5" || httpRequestMessage.RequestUri.DnsSafeHost == "mock.tradelight.net")
                    {
                        return true;
                    }

                    return policyErrors == System.Net.Security.SslPolicyErrors.None;
                }
            };

            using var httpClient = new HttpClient(handler);
            httpClient.Timeout = TimeSpan.FromSeconds(HttpTimeoutSecs);

            using var ms = new MemoryStream();
            var content = new StreamContent(ms);

            await this.AddFormField(ms, "formSource", "VXIC");
            await this.AddFormField(ms, "formUserId", this.settings.UserId);
            await this.AddFormField(ms, "formPassword", this.settings.UserPassword);
            await this.AddFormField(ms, "formFileEncoding", this.settings.FileEncoding);
            await this.AddFormField(ms, "formContentZipped", this.settings.Compressed.ToString().ToLower());
            await this.AddFormField(ms, "clientSoftwareId", this.settings.ClientSoftwareId);
            await this.AddFormField(ms, "clientIp", this.settings.ClientIp);
            await this.AddFormField(ms, "clientMacAddress", this.settings.ClientMacAddress);

            // this.logger.LogInformation("EposRequest" + xmlStream);
            await this.AddFileField(ms, xmlStream, fileName);
            await this.AddRequestEof(ms);

            this.logger.LogDebug("File " + fileName + " transfer to " + this.settings.ServerUrl);

            using var request = new HttpRequestMessage(HttpMethod.Post, this.settings.ServerUrl);
            request.Content = content;
            request.Headers.Remove("Accept");
            request.Headers.Remove("Cache-Control");
            request.Headers.Remove("Pragma");
            request.Headers.Remove("User-Agent");
            request.Headers.Remove("Expect");

            request.Content.Headers.Remove("Content-Type");
            request.Content.Headers.TryAddWithoutValidation("Content-Type", $"multipart/form-data; boundary={BoundaryHeaderValue}");

            request.Headers.TryAddWithoutValidation("Cache-Control", "no-cache");
            request.Headers.TryAddWithoutValidation("Pragma", "no-cache");
            request.Headers.TryAddWithoutValidation("User-Agent", "Java/1.8.0_212");
            request.Headers.TryAddWithoutValidation("Accept", "text/html, image/gif, image/jpeg, *; q=.2, */*; q=.2");

            ms.Seek(0, SeekOrigin.Begin);

            try
            {
                var resp = await httpClient.SendAsync(request);

                var status = int.Parse(this.GetFirstHeaderValue(resp.Headers, EposClientService.EposServerStatus));

                this.logger.LogDebug("Response [" + status + "][" + resp.StatusCode + "][" + (await resp.Content.ReadAsStringAsync()).Length + "]");

                return resp;
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex.ToString());

                throw ex;
            }
        }

        private async Task AddFormField(Stream networkStream, string paramName, string paramValue)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append($"{Boundary}\r\n");
            stringBuilder.Append("Content-Disposition: form-data; name=\"" + paramName + "\"\r\n");
            stringBuilder.Append("\r\n");
            stringBuilder.Append(paramValue + "\r\n");
            var bytes = Encoding.UTF8.GetBytes(stringBuilder.ToString());
            await networkStream.WriteAsync(bytes, 0, bytes.Length);
        }

        private async Task AddFileField(Stream networkStream, Stream fileContents, string fileName)
        {
            fileContents.Seek(0, SeekOrigin.Begin);

            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append($"{Boundary}\r\n");
            stringBuilder.Append("Content-Disposition: form-data;name=\"formXmlFile\"; filename=\"" + fileName + "\"\r\n");
            stringBuilder.Append("Content-Type: text/plain\r\n");
            stringBuilder.Append("\r\n");

            var bytes = Encoding.UTF8.GetBytes(stringBuilder.ToString());
            await networkStream.WriteAsync(bytes, 0, bytes.Length);

            byte[] data = new byte[BufferSize];

            // TODO: kp use here SharpZipLib instead the vulnerable and depricated: DotNetZip
            if (this.settings.Compressed)
            {
                var zip = new ZipOutputStream(networkStream);

                zip.PutNextEntry(new ZipEntry(fileName) { CompressionMethod = CompressionMethod.Deflated });

                int count;
                while ((count = await fileContents.ReadAsync(data, 0, BufferSize)) != 0)
                {
                    await zip.WriteAsync(data, 0, count);
                }

                zip.PutNextEntry(new ZipEntry("end") { CompressionMethod = CompressionMethod.Deflated });
            }
            else
            {
                int count;
                while ((count = await fileContents.ReadAsync(data, 0, BufferSize)) != 0)
                {
                    await networkStream.WriteAsync(data, 0, count);
                }
            }
        }

        private async Task AddRequestEof(Stream networkStream)
        {
            var bytes = Encoding.UTF8.GetBytes($"\r\n\r\n{Boundary}--\r\n");
            await networkStream.WriteAsync(bytes, 0, bytes.Length);
            await networkStream.FlushAsync();
        }

        private bool HasContent(HttpResponseMessage res)
        {
            if (res.Content.Headers.ContentLength.HasValue && res.Content.Headers.ContentLength.Value > 0)
            {
                return true;
            }

            return this.IsPdf(res.Headers);
        }

        private string GetFirstHeaderValue(HttpHeaders headers, string headerName)
        {
            return headers.TryGetValues(headerName, out IEnumerable<string> values) ? values.FirstOrDefault() : null;
        }

        private bool IsPdf(HttpHeaders headers)
        {
            if (headers.TryGetValues("isPdfResponse", out IEnumerable<string> values))
            {
                return values != null && values.Contains(Light.Easy.Domain.Common.Constants.Strings.True);
            }

            return false;
        }

        private async Task TrackStatusAsync(HttpResponseMessage res, EposFile file)
        {
            // todo: (sm 2024-04-23) vpn down.
            if (res == null)
            {
                return;
            }

            // if exception above RES is null
            var eposStatus = res == null ? 1 : int.Parse(this.GetFirstHeaderValue(res.Headers, EposClientService.EposServerStatus));

            var data = await res.Content.ReadAsStringAsync();

            var fileStatus = EEposFileStatus.Undefined;

            switch (eposStatus)
            {
                // 2024-04-01 sm: as of today we handle only file status
                case 1:
                case 14:
                    fileStatus = EEposFileStatus.Rejected;

                    await this.eposContext.ModifyMe((x) => { x.Stat.Rejected++; });

                    break;
                case 3:
                case 4:
                case 13:
                    fileStatus = EEposFileStatus.Failed;

                    await this.eposContext.ModifyMe((x) => { x.Stat.Failed++; });

                    break;
                default:
                    fileStatus = EEposFileStatus.Done;

                    await this.eposContext.ModifyMe((x) => { x.Stat.Done++; });

                    break;
            }

            await this.eposContext.ModifyFileAsync(
                EposFileCache.ForContainer(this.eposContext.UniqeClientId, file.Id),
                (f) =>
            {
                f.Status = (int)fileStatus;
            });

            /*
            EposServerStatus 3(status no schema) => copyResponseToErrorDir();
            EposServerStatus 4(status no schemaViolation) => copyResponseToErrorDir();
            EposServerStatus 13(status validation error and other) => copyResponseToErrorDir();

            EposServerStatus 1 => status malfunction => throw exception 1501042
            EposServerStatus 2 => status INCORECT USSER PASSWORD => throw exception 150106
            EposServerStatus 14 (status no database error) => logger.error 1501040(); return null;
            */
        }

        private string GetFilename(bool hasError, string orderId, int index)
        {
            var name = hasError ? $"{DateTime.Now.ToString(Domain.Constants.EposFileDateFormatForErrors)}-{orderId}{Light.Easy.Domain.Common.Constants.FileExtension.DotXml}" :
                index > 0 ? $"{DateTime.Now.ToString(Domain.Constants.EposFileDateFormat)}-ResponseRequest{Light.Easy.Domain.Common.Constants.FileExtension.DotXml}.combined.{index}" :
                    $"{DateTime.Now.ToString(Domain.Constants.EposFileDateFormat)}-ResponseRequest{Light.Easy.Domain.Common.Constants.FileExtension.DotXml}";

            // append epos cleint id to response => only if no error
            if (!hasError)
            {
                name = name.Replace(Easy.Domain.Common.Constants.FileExtension.DotXml, $".{this.eposContext.Client.Id}{Light.Easy.Domain.Common.Constants.FileExtension.DotXml}");
            }

            return name;
        }

        private async Task DeliverResponse(
            bool hasError,
            bool isPdf,
            string fileName,
            byte[] binary,
            string orderId)
        {
            string base64String = Convert.ToBase64String(binary);

            EposBridgeResponse model = new EposBridgeResponse
            {
                FileName = fileName,
                Xml = isPdf ? base64String : Encoding.UTF8.GetString(binary),
                HasError = hasError,
                IsPdf = isPdf,
                OrderId = orderId
            };

            try
            {
                string url = this.eposContext.Settings.CallbackUrl;

                var fileid = EposFileCache.ForContainer(this.eposContext.UniqeClientId, orderId);

                var file = await this.eposContext.GetFileAsync(fileid);

                if (file != null)
                {
                    // pdfs do not have file cahced.
                    if (!isPdf)
                    {
                        await this.eposContext.ModifyFileAsync(file.Id, (f) =>
                        {
                            f.Status = (int)EEposFileStatus.Done;

                            f.AddResponse(new EposFile()
                            {
                                Id = Guid.NewGuid().ToString(),
                                Filename = fileName,
                                Content = model.Xml
                            });
                        });
                    }

                    await this.eposContext.ModifyMe((x) =>
                    {
                        x.Stat.Done++;

                        if (isPdf)
                        {
                            x.Stat.Contracts++;
                        }
                    });

                    url = file != null && file.Callback != null ? file.Callback.Url : this.eposContext.Settings.CallbackUrl;
                }

                using var client = new HttpClient();

                var contentRaw = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url, contentRaw);

                if (!response.IsSuccessStatusCode)
                {
                    this.logger.LogInformation($"Callback error on {url}: {response.StatusCode} {model.FileName}");
                }
                else
                {
                    this.logger.LogInformation($"Response delivered successfully {url}: {response.StatusCode} {model.FileName}");
                }
            }
            catch (Exception ex)
            {
                this.logger.LogError("Exception caught: {Excepttion}", ex.ToString());
            }
        }
    }

    public class EposBridgeResponse
    {
        public string Xml { get; set; }

        public string FileName { get; set; }

        public bool IsPdf { get; set; }

        public bool HasError { get; set; }

        public string OrderId { get; set; }
    }
}
