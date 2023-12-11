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
            Trace.TraceInformation($"Sending message to connectionid: {GetConnectionId()}");
            await this.Clients.Client(this.GetConnectionId()).SendAsync("SendMessageToVfUser", message);
        }

        public async Task SendAvailabilityResponse(string message)
        {
            Trace.TraceInformation($"Sending message to all clients: {GetConnectionId()}");
            await this.Clients.All.SendAsync("SendAvailabilityResponse", message);
        }

        public string GetConnectionId() => this.Context.ConnectionId;
    }
}
