namespace Light.Easy.Gateway.Api.Messaging.Consumers
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Gateway.Api.Hubs;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Vf.BusinessLogic;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse;
    using Light.Easy.Web.Vf.Domain.Xml.SyncRetrieveGroupInformation;
    using MassTransit;
    using Microsoft.AspNetCore.SignalR;

    public class EposOutputMessageConsumer : IConsumer<EposOutputMessage>
    {
        private readonly IHubContext<PortalHub> portalHub;
        private readonly Light.Easy.Web.Otelo.BusinessLogic.CustomerService customerService;
        private readonly ICache cache;

        private readonly SemaphoreSlim _messageSemaphore = new SemaphoreSlim(1);
        private List<EposOutputMessage> _messageBuffer = new List<EposOutputMessage>();
        private DateTime _lastProcessedTime = DateTime.MinValue;

        public EposOutputMessageConsumer(IHubContext<PortalHub> portalHub, ICache cache, Web.Otelo.BusinessLogic.CustomerService customerService)
        {
            this.portalHub = portalHub;
            this.cache = cache;
            this.customerService = customerService;
        }

        public async Task Consume(ConsumeContext<EposOutputMessage> context)
        {
            await this._messageSemaphore.WaitAsync(); // Wait for semaphore to be available

            try
            {
                string xmlString = Encoding.UTF8.GetString(context.Message.XML);
                this._messageBuffer.Add(context.Message);

                if (this._messageBuffer.Count >= 2 && (DateTime.UtcNow - this._lastProcessedTime).TotalMilliseconds > 1000)
                {
                    _ = this._messageBuffer[0].UpdatedLoginData;

                    string xmlsyncRetrieveGroupInformation = Encoding.UTF8.GetString(this._messageBuffer[0].XML);
                    ResponseVfGroupGet syncRetrieveGroupInformationResponse = XmlSerializerExtensions.Deserialize<ResponseVfGroupGet>(xmlsyncRetrieveGroupInformation);

                    string xmlVF = Encoding.UTF8.GetString(this._messageBuffer[1].XML);
                    SubHandyVf vfReponse = XmlSerializerExtensions.Deserialize<SubHandyVf>(xmlVF);

                    //var processDTO = await this.customerService.GetCustomerAsync();

                    await this.cache.RemoveAsync("LoginData");
                    await this.portalHub.Clients.All.SendAsync("ReceiveCustomerLoginInformation", context.Message);
                    this._lastProcessedTime = DateTime.UtcNow;
                    this._messageBuffer.Clear();
                }
            }
            finally
            {
                this._messageSemaphore.Release(); // Release the semaphore
            }

            /*ResponseVfGroupGet syncRetrieveGroupInformationResponse = XmlSerializerExtensions.Deserialize<ResponseVfGroupGet>(xmlString);
            string retrieveGroupInformationResponseSerialized = JsonConvert.SerializeObject(syncRetrieveGroupInformationResponse);
            byte[] convertGroupInformationResponseToByteArray = Encoding.UTF8.GetBytes(retrieveGroupInformationResponseSerialized);
            context.Message.XML = convertGroupInformationResponseToByteArray;

            SubHandyVf vfReponse = XmlSerializerExtensions.Deserialize<SubHandyVf>(xmlString);
            string vfResponseSerialized = JsonConvert.SerializeObject(vfReponse);
            byte[] convertResponseToByteArray = Encoding.UTF8.GetBytes(vfResponseSerialized);
            context.Message.XML = convertResponseToByteArray;*/
        }
    }
}
