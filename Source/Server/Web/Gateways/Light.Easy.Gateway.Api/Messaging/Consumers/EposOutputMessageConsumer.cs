namespace Light.Easy.Gateway.Api.Messaging.Consumers
{
    using System;
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Gateway.Api.Hubs;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse;
    using Light.Easy.Web.Vf.Domain.Xml.SyncRetrieveGroupInformation;
    using MassTransit;
    using Microsoft.AspNetCore.SignalR;
    using Newtonsoft.Json;

    public class EposOutputMessageConsumer : IConsumer<EposOutputMessage>
    {
        private readonly IHubContext<PortalHub> portalHub;
        private readonly ICache cache;

        private static readonly SemaphoreSlim _messageSemaphore = new SemaphoreSlim(1);
        private static List<EposOutputMessage> _messageBuffer = new List<EposOutputMessage>();
        private static DateTime _lastProcessedTime = DateTime.MinValue;

        public EposOutputMessageConsumer(IHubContext<PortalHub> portalHub, ICache cache)
        {
            this.portalHub = portalHub;
            this.cache = cache;
        }

        public async Task Consume(ConsumeContext<EposOutputMessage> context)
        {
            await _messageSemaphore.WaitAsync(); // Wait for semaphore to be available

            try
            {
                _messageBuffer.Add(context.Message);

                if (_messageBuffer.Count >= 2 && (DateTime.UtcNow - _lastProcessedTime).TotalMilliseconds > 1000)
                {
                    //_ = this._messageBuffer[0].UpdatedLoginData;

                    string xmlsyncRetrieveGroupInformation = Encoding.UTF8.GetString(_messageBuffer[0].XML);
                    ResponseVfGroupGet syncRetrieveGroupInformationResponse = XmlSerializerExtensions.Deserialize<ResponseVfGroupGet>(xmlsyncRetrieveGroupInformation);

                    string xmlVF = Encoding.UTF8.GetString(_messageBuffer[1].XML);
                    SubHandyVf vfReponse = XmlSerializerExtensions.Deserialize<SubHandyVf>(xmlVF);

                    using (HttpClient httpClient = new HttpClient())
                    {
                        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", EasyPrincipal.GetToken(EasyPrincipal.GetSystem()));
                        var customerLoginOperationContext = this.cache.GetObject<OperationContextTyped<LoginData>>("LoginData");
                        string serializedContext = JsonConvert.SerializeObject(customerLoginOperationContext);
                        StringContent content = new StringContent(serializedContext, Encoding.UTF8, "application/json");

                        HttpResponseMessage response = await httpClient.PostAsync("http://localhost:5006/customer/load/vf", content);
                        if (response.IsSuccessStatusCode)
                        {
                        }
                    }

                    await this.cache.RemoveAsync("LoginData");
                    await this.portalHub.Clients.All.SendAsync("ReceiveCustomerLoginInformation", context.Message);
                    _lastProcessedTime = DateTime.UtcNow;
                    _messageBuffer.Clear();
                }
            }
            finally
            {
                _messageSemaphore.Release(); // Release the semaphore
            }
        }
    }
}
