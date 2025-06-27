using Light.Easy.Srg.Web.Hubs.Base;
using Light.Easy.Srg.Web.Hubs.Receivers;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace Light.Easy.Srg.Web.Hubs.Pesho
{
    public class PeshoHubSender : HubSenderBase<PeshoHubListener>
    {
        public PeshoHubSender(IHubContext<PeshoHubListener> hubContext) : base(hubContext)
        { }

        public async Task SendMessage(string user, string message)
        {
            await HubContext.Clients.All.SendAsync("ReceiveMessage", "PeshoUser " + user, message);
        }
    };
}
