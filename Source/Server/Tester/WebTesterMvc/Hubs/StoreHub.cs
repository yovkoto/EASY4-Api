namespace WebTesterMvc.Hubs
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Shared.Utils;
    using Microsoft.AspNetCore.SignalR;
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Threading.Tasks;

    public class StoreHub : Hub
    {
        public async Task SendMessage(string message)
        {
            var container = ContainerContext.Current.Configuration.GetContainer(Constants.Containers.Store);

            var res = NetHelper.Run(new NetRequest() { 
                    Method = HttpMethod.Post,
                    Url = NetPath.Combine(container.Url, "portfolio"),
                    Headers = new Dictionary<string, string>() { 
                        { Constants.Security.Token, EasyPrincipal.GetToken(EasyPrincipal.Test(message)) }
                    }
                }
            );

            if (res.StatusCode == System.Net.HttpStatusCode.OK)
            {
                await Clients.All.SendAsync("ReceiveMessage", "Process started for:" + message);
            }
            else
                await Clients.All.SendAsync("ReceiveMessage", "Err:" + res.Raw);
        }

        public async Task DeliverMessage(string type, string message)
        {
            await Clients.All.SendAsync(type, message);
        }
    }
}
