using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Light.Easy.DigitalSigner.Api")]
namespace Light.Easy.DigitalSigner.BusinessLogic
{

    using Light.Easy.DigitalSigner.BusinessLogic.Abstractions;
    using Light.Easy.DigitalSigner.Domain.Dtos;
    using Light.Easy.DigitalSigner.Domain.Settings;
    using Microsoft.Extensions.Options;
    using System;
    using System.Net.Http;
    using System.Text;
    using System.Threading.Tasks;

    internal class SignerService : ISignerService
    {
        private readonly DigitalSignerSettings options;
        private readonly HttpClient httpClient;
        public SignerService(IOptions<DigitalSignerSettings> options)
        {
            this.options = options.Value;
            this.httpClient = new HttpClient();
        }
        public async Task<string> SendSignRequest(SignStartRequest signStartRequest)
        {
            var modelToSend = new
            {
                signStartRequest.Ref,
                Product = 0,
                Add = 4194304,
                signStartRequest.Email,
                // Mobile = "+491711234567",
                // RedirectURL = new
                // {
                //     Success = "https://enajrpzow231.x.pipedream.net/redirect/Success?&orderId=[OrderId]&ref=[Ref]",
                //     Abort = "https://enajrpzow231.x.pipedream.net/redirect/Abort?&orderId=[OrderId]&ref=[Ref]"
                // },
                WebhookURL = new
                {
                    // AfterVideo = "https://enajrpzow231.x.pipedream.net/callback/AfterVideo?orderId=[OrderId]&ref=[Ref]",
                    OnFinal = options.OnFinalUrl, // "https://enajrpzow231.x.pipedream.net/callback/OnFinal?orderId=[OrderId]&ref=[Ref]"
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
                eSignPDF = new[] {
                    new {
                        Data = signStartRequest.Pdf,
                        Filename = "test.pdf",
                        // SignaturePosX = 35,
                        // SignaturePosY = 40,
                        Stamping = new [] {
                            new { Tag = "$#Customer#$" }
                        }
                    }
                }
            };

            var content = new StringContent(System.Text.Json.JsonSerializer.Serialize(modelToSend), Encoding.UTF8, "application/json");
            HttpResponseMessage response = await this.httpClient.PutAsync($"{this.options.ExternalSignerUrl}/putOrder", content);

            if (response.IsSuccessStatusCode)
            {
                var definition = new { OrderID = "", Ref = "" };
                string jsonResponseStr = await response.Content.ReadAsStringAsync();
                var responseJson = System.Text.Json.JsonSerializer.Deserialize<Domain.Dtos.IdNow.SignStartResponse>(jsonResponseStr);
                return responseJson.OrderID;
            }

            return null;
        }

        public Task<string> DownloadSignedBase64Pdf(string orderId) => throw new NotImplementedException();
    }
}
