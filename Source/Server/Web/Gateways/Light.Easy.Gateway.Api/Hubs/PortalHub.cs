namespace Light.Easy.Gateway.Api.Hubs
{
    using System.Diagnostics;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.SignalR;

    [Authorize]
    public class PortalHub : Hub
    {
        public async Task SendMessageToVfUser(string message)
        {
            Trace.TraceInformation($"Sending message to connectionid: {this.GetConnectionId()}");
            await this.Clients.Client(this.GetConnectionId()).SendAsync("SendMessageToVfUser", message);
        }

        public string GetConnectionId() => this.Context.ConnectionId;
    }
}
