namespace Light.Easy.Gateway.Api.Hubs
{
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.SignalR;

    public interface IDefConHub
    {
        Task DefConEdited();
    }

    public abstract class DefConHub : Hub<IDefConHub>
    {
    }
}
