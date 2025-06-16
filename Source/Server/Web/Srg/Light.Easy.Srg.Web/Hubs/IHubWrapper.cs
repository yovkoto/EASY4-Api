using System.Collections.Generic;

namespace Light.Easy.Srg.Web.Hubs
{
    public interface IHubWrapper
    {
        Dictionary<string, ConnectionDto> Connections { get; }

        void OnConnect(string connectionId, ConnectionDto dto);

        void OnDisconnect(string connectionId);
    }
}
