namespace Light.Easy.Gateway.Api.Hubs
{
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.SignalR;

    [Authorize]
    public class PortalHub : BaseHub
    {
        public async Task SendMessage(string username, string windowId, string data)
        {
            await SendMessageToSpecificUser(username, windowId, data, "ReceiveMessage");
        }
    }
}
