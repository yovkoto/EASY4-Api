using Microsoft.AspNetCore.SignalR;
using System.Collections.Generic;

namespace Light.Easy.Srg.Web.Hubs.Base
{
    public class HubSenderBase<THub> : IHubSender
        where THub : Hub
    {
        private object lockObject = new object();

        private Dictionary<string, ConnectionInfo> connections { get; } = new Dictionary<string, ConnectionInfo>();

        public Dictionary<string, ConnectionInfo> Connections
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

        public HubSenderBase(IHubContext<THub> hubContext)
        {
            HubContext = hubContext;
        }

        public void OnConnect(string connectionId, ConnectionInfo dto)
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
}
