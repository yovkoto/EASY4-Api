namespace Light.Easy.Srg.Web.Hubs.SRB
{
    using Light.Easy.Srg.Domain.Classes.DTO;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Outgoing;
    using Light.Easy.Srg.Web.Hubs.Base;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using System.Threading.Tasks;

    public class SRBHubSender : HubSenderBase<SRBHubListener>
    {
        public override string Name => "SRB";

        public SRBHubSender(
                                IHubContext<SRBHubListener> hubContext,
                                ILogger<SRBHubSender> logger
                            ) : base(hubContext, logger)
        { }

        public async Task RelayAsync(SRBPushModel pushModel)
        {
            //TODO: Security check based on the chainId, for now we rely on the windowId

            var windowId = pushModel.WindowId.ToString();
            var chainId = pushModel.SRBChainId;

            var cid = new CommunicationIdentifier(windowId, chainId);
            var requestType = pushModel.Type;

            var outgoingMessage = pushModel.ToOutgoingMessage();

            base.logger.LogInformation($"{cid.UniqueKey}: Relaying {requestType} \r\n {JsonConvert.SerializeObject(pushModel)} ");

            await base.SendMessage(cid, requestType, outgoingMessage);
        }
    };
}
