namespace Light.Easy.Srg.Web.Hubs.Availability
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming;
    using Light.Easy.Srg.Web.Hubs.Base;
    using Light.Easy.Srg.Web.Hubs.SRB;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using System.Dynamic;
    using System.IO;
    using System.Threading.Tasks;

    public class AvailabilityHubListener : HubListenerBase<AvailabilityStatisticsTracker, AvailabilityStatistics>
    {
        public AvailabilityHubListener(ILogger<AvailabilityHubListener> logger) : base(logger)
        { }

        public override async Task ProcessMessageInner(SRGIncomingMessage request)
        {
            var requestType = request.Type;

            var commChainId = request.CommunicationChainId;

            var connectionId = base.Context.ConnectionId;
            var windowId = base.Sender.GetWindowId(connectionId);

            switch (requestType)
            {
                case ERequestType.checkAvailability:
                    var str = await File.ReadAllTextAsync(Path.Combine("Static", "BFJ.json"));
                    var deserialized = JsonConvert.DeserializeObject<ExpandoObject>(str);

                    await HubProvider.AvailabillitySender.SendMessage(windowId, commChainId, requestType, deserialized);
                    break;


                default:
                    break;
            }

        }
    }
}