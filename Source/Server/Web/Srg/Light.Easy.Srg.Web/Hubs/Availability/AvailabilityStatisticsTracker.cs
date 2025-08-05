namespace Light.Easy.Srg.Web.Hubs.SRB
{
    using Light.Easy.Srg.Domain.Classes.ThreadSafe;
    using Light.Easy.Srg.Web.Hubs.Base;

    public class AvailabilityStatisticsTracker : StatisticsTrackerBase<AvailabilityStatistics>
    {
        public SynchronizedUlong TotalRelayDownstreams { get; set; } = new SynchronizedUlong();
        public SynchronizedUlong TotalRelayUpstreams { get; set; } = new SynchronizedUlong();
    }
}
