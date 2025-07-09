using Light.Easy.Domain.Common.Enums;
using Light.Easy.Srg.Web.Hubs.Base;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace Light.Easy.Srg.Web.Hubs.Availability
{
    public class AvailabilityHubSender : HubSenderBase<AvailabilityHubListener>
    {
        public AvailabilityHubSender(IHubContext<AvailabilityHubListener> hubContext) : base(hubContext)
        { }

        public async Task SendMessage(string connectionId, ERequestType requestType, object payload)
        {
            await HubContext.Clients.Client(connectionId).SendAsync("HandleResponse", requestType, payload);
        }
    };
}
