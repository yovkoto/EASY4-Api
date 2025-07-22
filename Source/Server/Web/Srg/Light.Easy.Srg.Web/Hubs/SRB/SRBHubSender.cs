namespace Light.Easy.Srg.Web.Hubs.SRB
{
    using Light.Easy.Srg.Web.Hubs.Base;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.Logging;

    public class SRBHubSender : HubSenderBase<SRBHubListener>
    {
        public override string Name => "SRB";

        public SRBHubSender(
                                IHubContext<SRBHubListener> hubContext,
                                ILogger<SRBHubSender> logger
                            ) : base(hubContext, logger)
        { }
    };
}
