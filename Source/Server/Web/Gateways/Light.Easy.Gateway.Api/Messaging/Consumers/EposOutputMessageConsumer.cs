namespace Light.Easy.Gateway.Api.Messaging.Consumers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Gateway.Api.Hubs;
    using MassTransit;
    using Microsoft.AspNetCore.SignalR;

    public class EposOutputMessageConsumer : IConsumer<EposOutputMessage>
    {
        private readonly IHubContext<PortalHub> portalHub;

        public EposOutputMessageConsumer(IHubContext<PortalHub> portalHub)
        {
            this.portalHub = portalHub;
        }

        public async Task Consume(ConsumeContext<EposOutputMessage> context)
        {
            // here I need to create process in DB for login user if succ
            await this.portalHub.Clients.All.SendAsync("ReceiveCustomerLoginInformation", context.Message);
        }
    }
}
