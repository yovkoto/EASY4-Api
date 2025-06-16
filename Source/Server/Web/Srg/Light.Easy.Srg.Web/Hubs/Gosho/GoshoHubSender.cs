using Light.Easy.Srg.Web.Hubs.Base;
using Light.Easy.Srg.Web.Hubs.Gosho;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace Light.Easy.Srg.Web.Hubs.Senders
{
    public class GoshoHubSender : HubSenderBase<GoshoHubListener>
    {
        public GoshoHubSender(IHubContext<GoshoHubListener> hubContext) : base(hubContext)
        { }

        public async Task SendMessage(string user, string message)
        {
            await HubContext.Clients.All.SendAsync("ReceiveMessage", "GoshoUser" + user, message);
        }
    };
}
