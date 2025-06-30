namespace Light.Easy.Gateway.Api.Messaging.Consumers
{
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Gateway.Api.Hubs;
    using Light.Easy.Gateway.Domain.PortalHub;
    using MassTransit;
    using Microsoft.AspNetCore.SignalR;
    using System.Threading.Tasks;

    public class PortalOutputMessageConsumer : IConsumer<PortalOutput>
    {
        private readonly IHubContext<PortalHub> portalHub;
        private readonly IBookingService bookingService;

        public PortalOutputMessageConsumer(
            IHubContext<PortalHub> portalHub,
            IBookingService bookingService)
        {
            this.portalHub = portalHub;
            this.bookingService = bookingService;
        }

        public async Task Consume(ConsumeContext<PortalOutput> context)
        {
            if (context.Message.ProcessDTO != null)
                await this.bookingService.Auto(context.Message.ProcessDTO);

            // string connectionId = context.Message.ProcessDTO.Customer.ConnectionId;
            string connectionId = string.Empty;
            await this.portalHub.Clients.Client(connectionId).SendAsync("SendMessageToVfUser", context.Message);
        }
    }
}
