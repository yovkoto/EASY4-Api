namespace Light.Easy.Srg.Web.Hubs.Base
{
    using System.Collections.Generic;

    public class StatisticsBase
    {
        public int CurrentConnections { get; set; }
        public int CurrentWindows { get; set; }
        public int CurrentCommunication { get; set; }

        public ulong TotalConnections { get; set; }
        public ulong TotalDisconnects { get; set; }
        public ulong TotalReconnects { get; set; }

        public ulong TotalGhostInactivityDisconnects { get; set; }
        public ulong TotalRealInactivityDisconnects { get; set; }
        public ulong TotalOtherDisconnectsWithException { get; set; }

        public Dictionary<string, ulong> Incoming { get; set; }
        public ulong TotalIncomingCount { get; set; }
        public ulong TotalIncomingSize { get; set; }

        public Dictionary<string, ulong> Outgoing { get; set; }
        public ulong TotalOutgoingCount { get; set; }
        public ulong TotalOutgoingSize { get; set; }

        public ulong TotalACK1s { get; set; }
        public ulong TotalACK2s { get; set; }
        public ulong TotalNacks { get; set; }
        public ulong TotalAck1Retries { get; set; }
    }
}
