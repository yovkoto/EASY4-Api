namespace Light.Easy.Srg.Web.Hubs.Base
{
    using Light.Easy.Srg.Domain.Classes.DTO;

    public interface IHubSender
    {
        string GetConnectionId(string windowId);

        string GetWindowId(string connectionId);

        string GetToken(string windowId);

        void OnDisconnect(string connectionId);

        void Identify(string windowId, string connectionId, string token);

        void HandleAckReceived(CommunicationIdentifier commId);

        void HandleAckSuccess(CommunicationIdentifier commId);

        void HandleNackFailure(CommunicationIdentifier commId, object failureInfo);
    }
}
