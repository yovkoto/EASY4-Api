namespace Light.Easy.Srg.Web.Hubs.SRB
{
    using Light.Easy.Srg.Web.Hubs.Base;

    public class AvailabilityStatistics : StatisticsBase
    {
        public int CurrentChainsCount { get; set; }
        public ulong TotalRelayDownstreams { get; set; }
        public ulong TotalRelayUpstreams { get; set; }
    }
}
