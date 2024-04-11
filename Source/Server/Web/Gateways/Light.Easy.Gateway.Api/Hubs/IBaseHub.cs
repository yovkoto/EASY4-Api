namespace Light.Easy.Gateway.Api.Hubs
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Security;
    using Microsoft.AspNetCore.SignalR;
    using System.Threading.Tasks;

    public interface IBaseHub<THub> : IHubContext<THub>, IHasId
        where THub : Hub
    {
        Task PushToWindow(string windowId, string method, object message);

        Task PushToAll (string method, object message);

        Task PushToAllUsers(OperationHub hub, object message);
    }
}
