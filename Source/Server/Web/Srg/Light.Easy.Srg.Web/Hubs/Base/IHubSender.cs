using Light.Easy.Srg.Domain.Classes.DTO;
using System.Collections.Generic;

namespace Light.Easy.Srg.Web.Hubs.Base
{
    public interface IHubSender
    {
        string GetConnectionId(string windowId);

        string GetWindowId(string connectionId);

        void OnConnect(string connectionId);

        void OnDisconnect(string connectionId);

        void Identify(string windowId, string connectionId);

        void HandleAckReceived(CommunicationIdentifier commId);

        void HandleAckSuccess(CommunicationIdentifier commId);

        void HandleNackFailure(CommunicationIdentifier commId, object failureInfo);
    }
}
