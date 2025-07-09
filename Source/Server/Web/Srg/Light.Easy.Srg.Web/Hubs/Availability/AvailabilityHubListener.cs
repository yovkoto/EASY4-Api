using Light.Easy.Domain.Common.Enums;
using Light.Easy.Srg.Domain.Classes.DTO.External.Requests;
using Light.Easy.Srg.Web.Hubs.Base;
using Sentry;
using System.IO;
using System.Threading.Tasks;

namespace Light.Easy.Srg.Web.Hubs.Availability
{
    public class AvailabilityHubListener : HubListenerBase
    {
        public async Task ProcessRequest(SRGDispatcherRequest request)
        {
            var requestType = request.Type;

            switch (requestType)
            {
                case ERequestType.checkAvailability:
                    var str = await File.ReadAllTextAsync(Path.Combine("Static", "BFJ.json"));

                    await HubProvider.AvailabillitySender.SendMessage(request.ConnectionId, requestType, str);
                    break;


                default:
                    break;
            }

        }
    }
}