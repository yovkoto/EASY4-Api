namespace Light.Easy.Gateway.Api.Hubs
{
    using Microsoft.AspNetCore.SignalR;
    using System.Threading.Tasks;

    public interface IDefConHub
    {
        Task DefConEdited();
    }

    public class DefConHub : Hub<IDefConHub>
    {
    }
}
