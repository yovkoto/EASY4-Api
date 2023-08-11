namespace Light.Easy.Gateway.Api.Messaging.Consumers
{
    using System.Text;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Gateway.Api.Hubs;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse;
    using MassTransit;
    using Microsoft.AspNetCore.SignalR;
    using MongoDB.Bson;
    using Newtonsoft.Json;

    public class EposOutputMessageConsumer : IConsumer<EposOutputMessage>
    {
        private readonly IHubContext<PortalHub> portalHub;
        private readonly ICache cache;

        public EposOutputMessageConsumer(IHubContext<PortalHub> portalHub, ICache cache)
        {
            this.portalHub = portalHub;
            this.cache = cache;
        }

        public async Task Consume(ConsumeContext<EposOutputMessage> context)
        {
            // here I need to create process in DB for login user if succ
            string xmlString = Encoding.UTF8.GetString(context.Message.XML);
            SubHandyVf vfReponse = XmlSerializerExtensions.Deserialize<SubHandyVf>(xmlString);
            string vfResponseSerialized = JsonConvert.SerializeObject(vfReponse);
            byte[] convertResponseToByteArray = Encoding.UTF8.GetBytes(vfResponseSerialized);
            context.Message.XML = convertResponseToByteArray;

            await this.cache.RemoveAsync("LoginData");
            await this.portalHub.Clients.All.SendAsync("ReceiveCustomerLoginInformation", context.Message);
        }
    }
}
