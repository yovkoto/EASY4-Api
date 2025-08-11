namespace Light.Easy.Srg.Web.Hubs.Base
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Srg.Domain.Classes.ThreadSafe;

    public class StatisticsTrackerBase<TStatistics>
        where TStatistics : StatisticsBase
    {
        public SynchronizedUlong TotalConnections { get; set; } = new SynchronizedUlong();
        public SynchronizedUlong TotalDisconnects { get; set; } = new SynchronizedUlong();
        public SynchronizedUlong TotalReconnects { get; set; } = new SynchronizedUlong();

        public SynchronizedUlong TotalGhostInactivityDisconnects { get; set; } = new SynchronizedUlong();
        public SynchronizedUlong TotalRealInactivityDisconnects { get; set; } = new SynchronizedUlong();
        public SynchronizedUlong TotalOtherDisconnectsWithException { get; set; } = new SynchronizedUlong();

        public CounterDictionary<ERequestType> Incoming = new CounterDictionary<ERequestType>();
        public SynchronizedUlong TotalIncomingCount { get; set; } = new SynchronizedUlong();
        public SynchronizedUlong TotalIncomingSize { get; set; } = new SynchronizedUlong();


        public CounterDictionary<ERequestType> Outgoing = new CounterDictionary<ERequestType>();
        public SynchronizedUlong TotalOutgoingCount { get; set; } = new SynchronizedUlong();
        public SynchronizedUlong TotalOutgoingSize { get; set; } = new SynchronizedUlong();

        public SynchronizedUlong TotalACK1s { get; set; } = new SynchronizedUlong();
        public SynchronizedUlong TotalACK2s { get; set; } = new SynchronizedUlong();
        public SynchronizedUlong TotalNacks { get; set; } = new SynchronizedUlong();
        public SynchronizedUlong TotalAck1Retries { get; set; } = new SynchronizedUlong();

        public StatisticsTrackerBase()
        { }

        public virtual void LoadStatistics(TStatistics statistics)
        {
            statistics.TotalConnections = TotalConnections.Value;
            statistics.TotalDisconnects = TotalDisconnects.Value;
            statistics.TotalReconnects = TotalReconnects.Value;

            statistics.Incoming = Incoming.ToStatisticsDictionary();
            statistics.TotalIncomingCount = TotalIncomingCount.Value;
            statistics.TotalIncomingSize = TotalIncomingSize.Value;

            statistics.Outgoing = Outgoing.ToStatisticsDictionary();
            statistics.TotalOutgoingCount = TotalOutgoingCount.Value;
            statistics.TotalOutgoingSize = TotalOutgoingSize.Value;

            statistics.TotalACK1s = TotalACK1s.Value;
            statistics.TotalACK2s = TotalACK2s.Value;
            statistics.TotalNacks = TotalNacks.Value;

            statistics.TotalAck1Retries = TotalAck1Retries.Value;
        }

    }
}
