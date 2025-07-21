namespace Light.Easy.Srg.Web.Hubs.Availability
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Outgoing;
    using Light.Easy.Srg.Web.Hubs.Base;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    public class AvailabilityHubSender : HubSenderBase<AvailabilityHubListener>
    {
        public override string Name => "Availability";

        public AvailabilityHubSender(IHubContext<AvailabilityHubListener> hubContext, ILogger<AvailabilityHubSender> logger) : base(hubContext, logger)
        { }

        public async Task SendMessage(string windowId, string communicationChainId, ERequestType communicationType, object payload)
        {
            var connectionId = base.GetConnectionId(windowId);

            var message = new OutgoingMessage()
            {
                CommunicationChainId = communicationChainId,
                Payload = payload
            };

            await HubContext.Clients.Client(connectionId).SendAsync("HandleMessage", communicationType, message);
        }
    };
}
