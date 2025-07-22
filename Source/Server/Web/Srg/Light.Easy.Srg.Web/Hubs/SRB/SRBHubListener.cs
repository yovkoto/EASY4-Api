namespace Light.Easy.Srg.Web.Hubs.SRB
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming;
    using Light.Easy.Srg.Web.Hubs;
    using Light.Easy.Srg.Web.Hubs.Base;
    using Microsoft.Extensions.Logging;
    using System.IO;
    using System.Threading.Tasks;

    public class SRBHubListener : HubListenerBase
    {
        public SRBHubListener(ILogger<SRBHubListener> logger) : base(logger)
        { }

        public override async Task ProcessMessage(IncomingMessage request)
        {
            var requestType = request.Type;

            var commChainId = request.CommunicationChainId;

            var connectionId = Context.ConnectionId;
            var windowId = Sender.GetWindowId(connectionId);

            switch (requestType)
            {
                case ERequestType.checkAvailability:
                    var str = await File.ReadAllTextAsync(Path.Combine("Static", "BFJ.json"));


                    await HubProvider.AvailabillitySender.SendMessage(windowId, commChainId, requestType, str);
                    break;


                default:
                    break;
            }

        }
    }
}