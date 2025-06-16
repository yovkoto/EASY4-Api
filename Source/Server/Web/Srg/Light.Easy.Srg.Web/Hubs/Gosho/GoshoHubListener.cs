using Light.Easy.Srg.Web.Hubs.Base;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace Light.Easy.Srg.Web.Hubs.Gosho
{
    public class GoshoHubListener : HubListenerBase
    {
        public async Task SendMessage(string user, string message)
        {
            //Direct communication (bypass the MasterHubDispatcher)
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}
