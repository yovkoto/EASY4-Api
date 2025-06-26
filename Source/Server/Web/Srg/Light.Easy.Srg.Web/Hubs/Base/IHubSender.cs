using System.Collections.Generic;

namespace Light.Easy.Srg.Web.Hubs.Base
{
    public interface IHubSender
    {
        Dictionary<string, ConnectionInfo> Connections { get; }

        void OnConnect(string connectionId, ConnectionInfo dto);

        void OnDisconnect(string connectionId);
    }
}
