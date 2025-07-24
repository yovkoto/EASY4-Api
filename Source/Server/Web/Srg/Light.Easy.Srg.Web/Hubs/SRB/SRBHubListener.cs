namespace Light.Easy.Srg.Web.Hubs.SRB
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Srg.BusinessLogic.Abstractions;
    using Light.Easy.Srg.Domain.Classes.DTO.External.Outgoing;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming;
    using Light.Easy.Srg.Web.Hubs;
    using Light.Easy.Srg.Web.Hubs.Base;
    using Microsoft.Extensions.Logging;
    using System;
    using System.IO;
    using System.Threading.Tasks;

    public class SRBHubListener : HubListenerBase
    {
        private readonly IE3SRBClient e3SRBClient;

        public SRBHubListener(IE3SRBClient e3SRBClient, ILogger<SRBHubListener> logger) : base(logger)
        {
            this.e3SRBClient = e3SRBClient;
        }

        public override async Task ProcessMessage(IncomingMessage request)
        {
            var requestType = request.Type;

            var commChainId = request.CommunicationChainId;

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

            var chainId = $"{Guid.NewGuid()}{Guid.NewGuid()}{Guid.NewGuid()}".Replace("-","");

            var srbMessage = SRBSignalRMessage.FromIncomingMessage( 
                                                                    request,
                                                                    srbChainId: chainId,
                                                                    windowId: windowId,
                                                                    connectionId: connectionId
                                                                    );

            await e3SRBClient.Relay(srbMessage);
        }
    }
}