namespace Light.Easy.Gateway.Api.Hubs
{
    using Microsoft.AspNetCore.SignalR;
    using System.Collections.Concurrent;
    using System.Threading.Tasks;

    public class PortalHub : Hub
    {
        //need to add param groupName maybe
        public async Task SendMessageToVfUser(string connectionId, string message)
        {
            await this.Clients.Group(connectionId).SendAsync("ReceiveCustomerLoginInformation", message);
            await this.Groups.AddToGroupAsync(this.Context.ConnectionId, connectionId);
        }
    }
}
