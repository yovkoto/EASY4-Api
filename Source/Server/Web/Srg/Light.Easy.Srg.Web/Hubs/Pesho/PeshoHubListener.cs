using Light.Easy.Srg.Web.Hubs.Base;
using System.Threading.Tasks;

namespace Light.Easy.Srg.Web.Hubs.Receivers
{
    public class PeshoHubListener : HubListenerBase
    {
        public async Task SendMessage(string user, string message)
        {
            await HubProvider.PeshoSender.SendMessage(user, message);
        }
    }
}