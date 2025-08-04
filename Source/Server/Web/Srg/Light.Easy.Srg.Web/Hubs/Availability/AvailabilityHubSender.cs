namespace Light.Easy.Srg.Web.Hubs.Availability
{
    using Light.Easy.Srg.Web.Hubs.Base;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.Logging;

    public class AvailabilityHubSender : HubSenderBase<AvailabilityHubListener>
    {
        public override string Name => "Availability";

        public override StatisticsTrackerBase StatisticsTracker { get; } = new StatisticsTrackerBase();

        public AvailabilityHubSender(
                                        IHubContext<AvailabilityHubListener> hubContext,
                                        ILogger<AvailabilityHubSender> logger
                                    ) : base(hubContext, logger)
        { }
    };
}
