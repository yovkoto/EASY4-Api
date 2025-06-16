using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;

namespace Light.Easy.Srg.Web.Hubs.Base
{
    public class HubListenerBase : Hub
    {
        private readonly IHubSender hubWrapper;

        public HubListenerBase()
        {
            hubWrapper = HubProvider.GetSender(GetType());
        }

        public override Task OnConnectedAsync()
        {
            var connId = Context.ConnectionId;

            var dto = new ConnectionInfo()
            {
                UserIdentifier = connId,
            };

            hubWrapper.OnConnect(connId, dto);

            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception exception)
        {
            var connId = Context.ConnectionId;

            hubWrapper.OnDisconnect(connId);

            return base.OnDisconnectedAsync(exception);
        }
    }
}
