using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace Light.Easy.Srg.Web.Hubs
{
    public class GoshoHub : HubBase
    {
        public async Task SendMessage(string user, string message)
        {
            //Direct communication (bypass the MasterHubDispatcher)
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}
