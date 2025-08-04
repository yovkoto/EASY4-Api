namespace Light.Easy.Srg.Web.Hubs.Base
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Srg.Domain.Classes;
    using System.Collections.Generic;

    public class StatisticsTrackerBase
    {
        public SynchronizedObject<ulong> TotalConnections { get; set; } = new SynchronizedObject<ulong>();
        public SynchronizedObject<ulong> TotalDisconnects { get; set; } = new SynchronizedObject<ulong>();
        public SynchronizedObject<ulong> TotalReconnects { get; set; } = new SynchronizedObject<ulong>();

        public SynchronizedObject<Dictionary<ERequestType, ulong>> Incoming = new SynchronizedObject<Dictionary<ERequestType, ulong>>();
        public SynchronizedObject<ulong> TotalIncomingCount { get; set; } = new SynchronizedObject<ulong>();
        public SynchronizedObject<ulong> TotalIncomingSize { get; set; } = new SynchronizedObject<ulong>();

        public SynchronizedObject<Dictionary<ERequestType, ulong>> Outgoing = new SynchronizedObject<Dictionary<ERequestType, ulong>>();
        public SynchronizedObject<ulong> TotalOutgoingCount { get; set; } = new SynchronizedObject<ulong>();
        public SynchronizedObject<ulong> TotalOutgoingSize { get; set; } = new SynchronizedObject<ulong>();

        public SynchronizedObject<ulong> TotalACK1s { get; set; } = new SynchronizedObject<ulong>();
        public SynchronizedObject<ulong> TotalACK2s { get; set; } = new SynchronizedObject<ulong>();
        public SynchronizedObject<ulong> TotalNacks { get; set; } = new SynchronizedObject<ulong>();
        public SynchronizedObject<ulong> TotalAck1Retries { get; set; } = new SynchronizedObject<ulong>();

        public StatisticsTrackerBase()
        {
            this.Incoming.Mutate((x) => new Dictionary<ERequestType, ulong>());
            this.Outgoing.Mutate((x) => new Dictionary<ERequestType, ulong>());
        }

        public virtual void LoadStatistics(StatisticsBase statistics)
        {
            statistics.TotalConnections = TotalConnections.Value;
            statistics.TotalDisconnects = TotalDisconnects.Value;
            statistics.TotalReconnects = TotalReconnects.Value;

            statistics.Incoming = Incoming.CloneDictionary<string, ulong>();
            statistics.TotalIncomingCount = TotalIncomingCount.Value;
            statistics.TotalIncomingSize = TotalIncomingSize.Value;

            statistics.Outgoing = Outgoing.CloneDictionary<string, ulong>();
            statistics.TotalOutgoingCount = TotalOutgoingCount.Value;
            statistics.TotalOutgoingSize = TotalOutgoingSize.Value;

            statistics.TotalACK1s = TotalACK1s.Value;
            statistics.TotalACK2s = TotalACK2s.Value;
            statistics.TotalNacks = TotalNacks.Value;

            statistics.TotalAck1Retries = TotalAck1Retries.Value;
        }

    }
}
