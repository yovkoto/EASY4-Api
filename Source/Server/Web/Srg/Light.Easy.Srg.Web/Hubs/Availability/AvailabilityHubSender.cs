namespace Light.Easy.Srg.Web.Hubs.Availability
{
    using Light.Easy.Srg.Web.Hubs.Base;
    using Light.Easy.Srg.Web.Hubs.SRB;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.Logging;

    public class AvailabilityHubSender : HubSenderBase<AvailabilityHubListener, AvailabilityStatisticsTracker, AvailabilityStatistics>
    {
        public override string Name => "Availability";

        public override AvailabilityStatisticsTracker StatisticsTracker { get; } = new AvailabilityStatisticsTracker();

        public AvailabilityHubSender(
                                        IHubContext<AvailabilityHubListener> hubContext,
                                        ILogger<AvailabilityHubSender> logger
                                    ) : base(hubContext, logger)
        { }
    };
}
