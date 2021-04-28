namespace Light.Easy.Epos.BusinessLogic
{
    using Ionic.Zip;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain;
    using Light.Easy.Epos.Domain.Configuration;


    using Microsoft.Extensions.Options;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net.Http;
    using System.Text;
    using System.Threading.Tasks;

    public class EposClientService : IEposClientService
    {
        const string Boundary = "----<!>--<!--<!--</?>";
        const string BoundaryHeaderValue = "--<!>--<!--<!--</?>";
        const int BufferSize = 2048;
        const string ResponseRequestFileName = "ResponseRequest.xml";
        const string ResponseRequest = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<Abholen xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""DEU_RESPONSE_REQUEST_2011_001.xsd"">
  <Antworten>
    <Auftragsbearbeitungsstatus>auch teilweise bearbeitete Aufträge</Auftragsbearbeitungsstatus>
    <Antwortsendestatus>nur noch nicht gesendete Antworten</Antwortsendestatus>
    <MaximaleAnzahlAntworten>100</MaximaleAnzahlAntworten>
  </Antworten>
</Abholen>";

        private readonly EposSettings settings;

        public EposClientService(IOptionsMonitor<EposSettings> settings)
        {
            this.settings = settings.CurrentValue;
        }

        public async Task<Stream> MakeRequest(Stream xmlStream, RequestSettings requestSettings)
        {
            var res = await this.MakeRequestInternal(xmlStream, Guid.NewGuid().ToString() + ".xml");

            if (res.IsSuccessStatusCode)
            {
                if (IsXmlResponse(res))
                {
                    return await res.Content.ReadAsStreamAsync();
                }
                return await this.WaitForResponse(requestSettings);
            }

            return null;
        }

        private async Task<HttpResponseMessage> MakeRequestInternal(Stream xmlStream, string fileName)
        {
            using HttpClient httpClient = new HttpClient();

            using var ms = new MemoryStream();
            using var content = new StreamContent(ms);

            await this.AddFormField(ms, "formSource", "VXIC");
            await this.AddFormField(ms, "formUserId", settings.UserId);
            await this.AddFormField(ms, "formPassword", settings.UserPassword);
            await this.AddFormField(ms, "formFileEncoding", settings.FileEncoding);
            await this.AddFormField(ms, "formContentZipped", settings.Compressed.ToString().ToLower());
            await this.AddFormField(ms, "clientSoftwareId", settings.ClientSoftwareId);
            await this.AddFormField(ms, "clientIp", settings.ClientIp);
            await this.AddFormField(ms, "clientMacAddress", settings.ClientMacAddress);
            await this.AddFileField(ms, xmlStream, fileName);
            await this.AddRequestEof(ms);

            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, this.settings.ServerUrl)
            {
                Content = content
            };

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
            return await httpClient.SendAsync(request);
        }

        private async Task<Stream> WaitForResponse(RequestSettings requestSettings)
        {
            while (true)
            {
                var bytes = Encoding.UTF8.GetBytes(ResponseRequest);
                var ms = new MemoryStream(bytes);
                var res = await this.MakeRequestInternal(ms, ResponseRequestFileName);

                if (res.IsSuccessStatusCode)
                {
                    if (res.Content.Headers.ContentLength > 0) // TODO check if we have content len and is not pdf
                    {
                        var xmlStream = await res.Content.ReadAsStreamAsync();
                        return xmlStream;
                    }

                    await Task.Delay(requestSettings.DelaySecs * 1000);
                }
                else
                {
                    return await res.Content.ReadAsStreamAsync(); // TODO error here ?
                }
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

            if (this.settings.Compressed)
            {
                var zip = new ZipOutputStream(networkStream, true);

                var entry = zip.PutNextEntry(fileName);
                entry.CompressionMethod = CompressionMethod.Deflate;
                int count;
                while ((count = await fileContents.ReadAsync(data, 0, BufferSize)) != 0)
                {
                    await zip.WriteAsync(data, 0, count);
                }
                zip.PutNextEntry("end");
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

        private bool IsXmlResponse(HttpResponseMessage res)
        {
            if (int.TryParse(this.GetFirstHeaderValue(res, "Content-Type"), out int len) && len > 0)
            {
                return true;
            }

            return GetFirstHeaderValue(res, "isPdfResponse") == "true";
        }

        private string GetFirstHeaderValue(HttpResponseMessage res, string headerName)
        {
            IEnumerable<string> values;
            if (res.Headers.TryGetValues(headerName, out values))
            {
                return values.FirstOrDefault();
            }

            return null;
        }
    }
}
