namespace Light.Easy.Srg.Web.Hubs.SRB
{
    using Light.Easy.Srg.Domain.Classes.DTO;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming;
    using Light.Easy.Srg.Domain.Classes.ThreadSafe;
    using Light.Easy.Srg.Web.Hubs.Base;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.Logging;
    using System.Runtime.CompilerServices;
    using System.Threading.Tasks;

    public class SRBHubSender : HubSenderBase<SRBHubListener, SRBStatisticsTracker, SRBStatistics>
    {
        private static SynchronizedStringMap srbChainIdsToWindowIds = new SynchronizedStringMap();

        public override string Name => "SRB";

        public override SRBStatisticsTracker StatisticsTracker { get; } = new SRBStatisticsTracker();

        public SRBHubSender(
                                IHubContext<SRBHubListener> hubContext,
                                ILogger<SRBHubSender> logger
                            ) : base(hubContext, logger)
        { }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static string GetWindowIdForChain(string chainId)
        {
            return srbChainIdsToWindowIds[chainId];
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DefineSRBChain(string srbChainId, string windowId)
        {
            srbChainIdsToWindowIds[srbChainId] = windowId;
        }

        public async Task RelayUpstream(SRBPushModel pushModel)
        {
            var chainId = pushModel.SRBChainId;
            var windowId = GetWindowIdForChain(chainId);

            var cid = new CommunicationIdentifier(windowId, chainId);
            var requestType = pushModel.Type;

            var outgoingMessage = pushModel.ToOutgoingMessage();

            base.logger.LogInformation($"{cid.UniqueKey}: Relaying {requestType}\r\n {pushModel.ToLogString()}");

            await base.SendMessage(cid, requestType, outgoingMessage);

            this.StatisticsTracker.TotalRelayUpstreams.Increment();
        }

        public override void Purge()
        {
            base.Purge();

            srbChainIdsToWindowIds.Clear();
        }

        public override object RenderStatistics(SRBStatistics statistics)
        {
            base.RenderStatistics(statistics);
            statistics.CurrentChainsCount = srbChainIdsToWindowIds.Count;

            return statistics;
        }
    };
}
