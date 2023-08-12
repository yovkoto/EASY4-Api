using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Light.Easy.DigitalSigner.Api")]

namespace Light.Easy.DigitalSigner.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Text;
    using System.Threading.Tasks;
    using Light.Easy.DigitalSigner.BusinessLogic.Abstractions;
    using Light.Easy.DigitalSigner.Domain.Dtos;
    using Light.Easy.DigitalSigner.Domain.Messages;
    using Light.Easy.DigitalSigner.Domain.Settings;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Microsoft.Extensions.Options;
    using static Light.Easy.Domain.Common.Constants;

    internal class SignerService : ISignerService
    {
        private readonly DigitalSignerSettings options;
        private readonly HttpClient httpClient;

        public SignerService(IOptions<DigitalSignerSettings> options)
        {
            this.options = options.Value;

            this.httpClient = new HttpClient();
        }

        public async Task<SignStartResponse> SendSignRequest(SignStartRequestMessage signStartRequest)
        {
            var tags = signStartRequest.GetTags();

            if (tags == null || tags.Count() == 0)
            {
                throw new EasyException(ErrorCodes.Container.DigitalSign.MissingTags);
            }

            var modelToSend = new
            {
                Ref = signStartRequest.OrderId,
                Product = 19, // was 0
                Add = 132, // if 4194304 -> not working
                signStartRequest.Email,
                getDeepLink = true,

                // Mobile = "+491711234567",
                // RedirectURL = new
                // {
                //     Success = "https://enajrpzow231.x.pipedream.net/redirect/Success?&orderId=[OrderId]&ref=[Ref]",
                //     Abort = "https://enajrpzow231.x.pipedream.net/redirect/Abort?&orderId=[OrderId]&ref=[Ref]"
                // },
                WebhookURL = new
                {
                    // AfterVideo = "https://enajrpzow231.x.pipedream.net/callback/AfterVideo?orderId=[OrderId]&ref=[Ref]",
                    OnFinal = this.options.OnFinalUrl, // "https://enajrpzow231.x.pipedream.net/callback/OnFinal?orderId=[OrderId]&ref=[Ref]"

                    // OnError = "https://enajrpzow231.x.pipedream.net/callback/OnError?orderId=[OrderId]&ref=[Ref]",
                    // OnVideoError = "https://enajrpzow231.x.pipedream.net/callback/OnVideoError?orderId=[OrderId]&ref=[Ref]",
                    // OnStatusChange = "https://enajrpzow231.x.pipedream.net/callback/OnStatusChange?orderId=[OrderId]&ref=[Ref]"
                },
                IdentData = new
                {
                    signStartRequest.Gender,
                    signStartRequest.Firstname,
                    signStartRequest.Surname,
                    CollectedBy = $"{signStartRequest.Username}{signStartRequest.Firstname}{signStartRequest.Surname}" // Collected by is the name of the dealer (VOID (Username) First Name Lastname).
                },
                eSignPDF = new[]
                {
                    new
                    {
                        Data = await signStartRequest.Pdf.Value,
                        Filename = "test.pdf",
                        Stamping = new [] { tags.Select(x => new { Tag = x }).ToArray() }
                    }
                }
            };

            if (!this.httpClient.DefaultRequestHeaders.Contains("Authorization"))
            {
                this.httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", this.options.AuthAttribute);
            }

            var content = new StringContent(System.Text.Json.JsonSerializer.Serialize(modelToSend), Encoding.UTF8, "application/json");

            HttpResponseMessage response = null;

            try
            {
                response = await this.httpClient.PutAsync($"{this.options.ExternalSignerUrl}/putOrder", content);
                response.EnsureSuccessStatusCode();
                string jsonResponseStr = await response.Content.ReadAsStringAsync();
                var responseJson = System.Text.Json.JsonSerializer.Deserialize<Domain.Dtos.IdNow.SignStartResponse>(jsonResponseStr);
                return new SignStartResponse() { ExternalOrderId = responseJson.OrderID };
            }
            catch (Exception ex)
            {
                string errorString = ex.ToString() + Environment.NewLine;

                if (response != null)
                {
                    errorString += $"{(int)response.StatusCode} {response.ReasonPhrase}{Environment.NewLine}";
                    string respContent = await response.Content?.ReadAsStringAsync();
                    errorString += $"{respContent}{Environment.NewLine}";
                }

                throw new EasyException(Constants.ErrorCodes.PdfSigner.InitialCallToRegisterPdfForSigningFailed, errorString);
            }
        }

        public async Task<Document> DownloadSignedBase64Pdf(string externalOrderId)
        {
            if (!this.httpClient.DefaultRequestHeaders.Contains("Authorization"))
            {
                this.httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", this.options.AuthAttribute);
            }

            HttpResponseMessage response = await this.httpClient.GetAsync($"{this.options.ExternalSignerUrl}/getESignPDF/{externalOrderId}");

            if (response.IsSuccessStatusCode)
            {
                string jsonResponseStr = await response.Content.ReadAsStringAsync();

                var responseJson = System.Text.Json.JsonSerializer.Deserialize<Domain.Dtos.IdNow.DownloadSignedPdfResponse>(jsonResponseStr);

                if (responseJson.PDFs != null && responseJson.PDFs.Length > 0)
                {
                    return new Document() {
                        ContentType = Constants.HttpContentType.ApplicationPdf,
                        Name = responseJson.PDFs[0].Filename,
                        Content = responseJson.PDFs[0].Base64Data
                    };
                }
                else
                {
                    throw new EasyException(Constants.ErrorCodes.PdfSigner.DownloadCallPdfForSigningFailed);
                }
            }
            else
            {
                throw new EasyException(Constants.ErrorCodes.PdfSigner.DownloadCallPdfForSigningFailed);
            }
        }

        public async Task<IEnumerable<Document>> DownloadImagesBase64(string externalOrderId)
        {
            if (!this.httpClient.DefaultRequestHeaders.Contains("Authorization"))
            {
                this.httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", this.options.AuthAttribute);
            }

            HttpResponseMessage response = await this.httpClient.GetAsync($"{this.options.ExternalSignerUrl}/getImages/{externalOrderId}");

            if (response.IsSuccessStatusCode)
            {
                string jsonResponseStr = await response.Content.ReadAsStringAsync();

                var responseJson = System.Text.Json.JsonSerializer.Deserialize<DownloadImagesResponse>(jsonResponseStr);

                if (responseJson.Images != null)
                {
                    return responseJson
                        .Images.Select(x => x.ToDocument())
                        .ToList();
                }
                else
                {
                    throw new EasyException(Constants.ErrorCodes.PdfSigner.DownloadCallPdfForSigningFailed);
                }
            }
            else
            {
                throw new EasyException(Constants.ErrorCodes.PdfSigner.DownloadCallPdfForSigningFailed);
            }
        }
    }
}
