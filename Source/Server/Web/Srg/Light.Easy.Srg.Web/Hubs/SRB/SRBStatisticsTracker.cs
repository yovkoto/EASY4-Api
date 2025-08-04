namespace Light.Easy.Srg.Web.Hubs.SRB
{
    using Light.Easy.Srg.Domain.Classes;
    using Light.Easy.Srg.Web.Hubs.Base;

    public class SRBStatisticsTracker : StatisticsTrackerBase
    {
        public SynchronizedObject<ulong> TotalRelayDownstreams { get; set; } = new SynchronizedObject<ulong>();
        public SynchronizedObject<ulong> TotalRelayUpstreams { get; set; } = new SynchronizedObject<ulong>();


        public override void LoadStatistics(StatisticsBase statistics)
        {
            var srbStats = (SRBStatistics)statistics;

            base.LoadStatistics(statistics);

            srbStats.TotalRelayDownstreams = TotalRelayDownstreams.Value;
            srbStats.TotalRelayUpstreams = TotalRelayUpstreams.Value;
        }
    }
}
