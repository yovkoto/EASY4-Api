namespace Light.Easy.Srg.Web.Hubs.Senders
{
    using Light.Easy.Srg.Web.Hubs.Base;
    using Light.Easy.Srg.Web.Hubs.Gosho;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    public class GoshoHubSender : HubSenderBase<GoshoHubListener>
    {
        public override string Name => "Gosho";

        public GoshoHubSender(IHubContext<GoshoHubListener> hubContext, ILogger<GoshoHubSender> logger) : base(hubContext, logger)
        { }

        public async Task SendMessage(string user, string message)
        {
            await HubContext.Clients.All.SendAsync("ReceiveMessage", "GoshoUser" + user, message);
        }
    };
}
