namespace Light.Easy.Gateway.Api.Hubs
{
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.SignalR;

    //public static class HubExtensions
    //{
    //    public static async Task PushToAll<T>(this IHubContext<T> hub, string method, object message)
    //        where T : Hub, IBaseHub<T>
    //    {
    //        await hub.Clients.All.SendAsync(method, message);
    //    }

    //    public static async Task PushToWindow<T>(this IHubContext<T> hub, string windowId, string method, object message)
    //        where T : Hub, IBaseHub<T>
    //    {
    //        await hub.Clients.All.SendAsync(windowId, method, message);
    //    }
    //}
}