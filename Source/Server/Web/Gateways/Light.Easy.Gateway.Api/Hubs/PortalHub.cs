namespace Light.Easy.Gateway.Api.Hubs
{
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.SignalR;

    [Authorize]
    public class PortalHub : BaseHub
    {
        public async Task SomeHubMethod(string message, string windowId, string connectionId, string username)
        {
            await SendMessageToSpecificUser(username, windowId, message, "ReceiveMessage");
        }
    }
}
