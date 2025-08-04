namespace Light.Easy.Srg.Web.Hubs.Base
{
    public class StatisticsBase
    {
        public int CurrentConnections { get; set; }
        public int CurrentWindows { get; set; }
        public int CurrentCommunication { get; set; }
        public ulong TotalConnections { get; set; }
        public ulong TotalDisconnects { get; set; }
        public ulong TotalReconnects { get; set; }
        public ulong TotalIncomingCount { get; set; }
        public ulong TotalIncomingSize { get; set; }
        public ulong TotalOutgoingCount { get; set; }
        public ulong TotalOutgoingSize { get; set; }
        public ulong TotalACK1s { get; set; }
        public ulong TotalACK2s { get; set; }
        public ulong TotalNacks { get; set; }
        public ulong TotalAck1Retries { get; set; }
    }
}
