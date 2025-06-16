using Microsoft.AspNetCore.SignalR;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Light.Easy.Srg.Web.Hubs
{
    public class HubWrapper<THub> : IHubWrapper
        where THub : Hub
    {
        private object lockObject = new object();

        private Dictionary<string, ConnectionDto> connections { get; } = new Dictionary<string, ConnectionDto>();

        public Dictionary<string, ConnectionDto> Connections
        {
            get
            {
                lock (lockObject)
                {
                    return connections;
                }
            }
        }

        public IHubContext<THub> HubContext { get; }

        public HubWrapper(IHubContext<THub> hubContext)
        {
            HubContext = hubContext;
        }

        public void OnConnect(string connectionId, ConnectionDto dto)
        {
            lock (lockObject)
            {
                connections.Add(connectionId, dto);
            }
        }

        public void OnDisconnect(string connectionId)
        {
            lock (lockObject)
            {
                if (connections.ContainsKey(connectionId))
                {
                    connections.Remove(connectionId);
                }
            }
        }
    }

    public class PeshoHubWrapper : HubWrapper<PeshoHub>
    {
        public PeshoHubWrapper(IHubContext<PeshoHub> hubContext) : base(hubContext)
        { }

        public async Task SendMessage(string user, string message)
        {
            await HubContext.Clients.All.SendAsync("ReceiveMessage", "PeshoUser " + user, message);
        }
    };

    public class GoshoHubWrapper : HubWrapper<GoshoHub>
    {
        public GoshoHubWrapper(IHubContext<GoshoHub> hubContext) : base(hubContext)
        {
        }

        public async Task SendMessage(string user, string message)
        {
            await HubContext.Clients.All.SendAsync("ReceiveMessage", "GoshoUser" + user, message);
        }
    };
}
