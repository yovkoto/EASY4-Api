using System.Threading.Tasks;

namespace Light.Easy.Srg.Web.Hubs
{
    public class PeshoHub : HubBase
    {
        public async Task SendMessage(string user, string message)
        {
            await MasterHubDispatcher.Pesho.SendMessage(user, message);
        }
    }
}