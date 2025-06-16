using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;

namespace Light.Easy.Srg.Web.Hubs
{
    public class ConnectionDto
    {
        public string UserIdentifier { get; set; }
    }

    public class HubBase : Hub
    {
        private readonly IHubWrapper hubWrapper;

        public HubBase()
        {
            hubWrapper = MasterHubDispatcher.GetWrapper(GetType());
        }

        public override Task OnConnectedAsync()
        {
            var connId = Context.ConnectionId;

            var dto = new ConnectionDto()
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
