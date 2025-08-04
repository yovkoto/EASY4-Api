namespace Light.Easy.Srg.Web.Hubs.SRB
{
    using Light.Easy.Srg.Domain.Classes.DTO;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming;
    using Light.Easy.Srg.Web.Hubs.Base;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.Logging;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public class SRBHubSender : HubSenderBase<SRBHubListener, SRBStatisticsTracker, SRBStatistics>
    {
        private static object srbChainsLockObject = new object();
        private static Dictionary<string, string> srbChainIdsToWindowIds = new Dictionary<string, string>();

        public override string Name => "SRB";

        public override SRBStatisticsTracker StatisticsTracker { get; } = new SRBStatisticsTracker();

        public SRBHubSender(
                                IHubContext<SRBHubListener> hubContext,
                                ILogger<SRBHubSender> logger
                            ) : base(hubContext, logger)
        { }

        private static string GetWindowIdForChain(string chainId)
        {
            lock (srbChainsLockObject)
            {
                return srbChainIdsToWindowIds[chainId];
            }
        }

        public static void DefineSRBChain(string srbChainId, string windowId)
        {
            lock (srbChainsLockObject)
            {
                srbChainIdsToWindowIds[srbChainId] = windowId;
            }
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

        public override object RenderStatistics(SRBStatistics statistics)
        {
            base.RenderStatistics(statistics);

            lock (srbChainsLockObject)
            {
                statistics.CurrentChainsCount = srbChainIdsToWindowIds.Count;
            }

            return statistics;
        }
    };
}
