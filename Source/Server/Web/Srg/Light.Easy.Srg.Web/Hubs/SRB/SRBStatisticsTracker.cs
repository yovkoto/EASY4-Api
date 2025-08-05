namespace Light.Easy.Srg.Web.Hubs.SRB
{
    using Light.Easy.Srg.Domain.Classes.ThreadSafe;
    using Light.Easy.Srg.Web.Hubs.Base;

    public class SRBStatisticsTracker : StatisticsTrackerBase<SRBStatistics>
    {
        public SynchronizedUlong TotalRelayDownstreams { get; set; } = new SynchronizedUlong();
        public SynchronizedUlong TotalRelayUpstreams { get; set; } = new SynchronizedUlong();


        public override void LoadStatistics(SRBStatistics statistics)
        {
            base.LoadStatistics(statistics);

            statistics.TotalRelayDownstreams = TotalRelayDownstreams.Value;
            statistics.TotalRelayUpstreams = TotalRelayUpstreams.Value;
        }
    }
}
