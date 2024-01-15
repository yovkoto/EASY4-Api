namespace Light.Easy.Gateway.Api.Hubs
{
    using Light.Easy.Domain.Common.Interfaces;
    using System.Threading.Tasks;

    public interface IBaseHub : IHasId
    {
        Task PushToWindow(string windowId, string method, object message);
    }
}
