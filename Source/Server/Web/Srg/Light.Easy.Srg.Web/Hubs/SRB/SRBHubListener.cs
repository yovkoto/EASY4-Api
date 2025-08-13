namespace Light.Easy.Srg.Web.Hubs.SRB
{
    using Light.Easy.Srg.BusinessLogic.Abstractions;
    using Light.Easy.Srg.Domain.Classes.DTO.External.Outgoing;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming;
    using Light.Easy.Srg.Web.Hubs.Base;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Threading.Tasks;

    public class SRBHubListener : HubListenerBase<SRBStatisticsTracker, SRBStatistics>
    {
        private readonly IE3SRBClient e3SRBClient;

        public SRBHubListener(IE3SRBClient e3SRBClient, ILogger<SRBHubListener> logger) : base(logger)
        {
            this.e3SRBClient = e3SRBClient;
        }

        public override async Task ProcessMessageInner(SRGIncomingMessage message)
        {
            var requestType = message.Type;

            var commChainId = message.CommunicationChainId;

            var connectionId = Context.ConnectionId;

            Guid windowId;

            //The assumption is that we'll be moving away from a simple GUID to a more secure key.
            //But E3 wants a guid
            //So, we'll just send an empty one.
            var senderWindowId = Sender.GetWindowId(connectionId);
            if (!Guid.TryParse(senderWindowId, out windowId))
            {
                windowId = Guid.Empty;
            }

            var chainId = $"{Guid.NewGuid()}{Guid.NewGuid()}{Guid.NewGuid()}".Replace("-", "");

            SRBHubSender.DefineSRBChain(chainId, senderWindowId);

            //This is some E3 quirk right there. For some reason, it expects a GUID for connection Id,
            //even though signalR connection Ids are not GUIDs.
            //Putting a dummy GUID there.
            var pseudoConnectionId = Guid.NewGuid().ToString();
            this.logger.LogInformation($"{connectionId}: Pseudo connection Id generated: {pseudoConnectionId}");

            var srbMessage = SRBSignalRMessage.FromIncomingMessage(
                                                                    message,
                                                                    srbChainId: chainId,
                                                                    windowId: windowId,
                                                                    connectionId: pseudoConnectionId
                                                                    );

            await e3SRBClient.RelayDownstream(srbMessage);

            HubProvider.SRBSender.StatisticsTracker.TotalRelayDownstreams.Increment();
        }
    }
}