namespace Light.Easy.Srg.Web.Hubs.Base
{
    using Light.Easy.Srg.Domain.Classes.DTO;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming;

    public interface IHubSender<TStatisticsTracker, TStatistics>
        where TStatistics: StatisticsBase
        where TStatisticsTracker : StatisticsTrackerBase<TStatistics>
    {
        TStatisticsTracker StatisticsTracker { get; }

        string GetConnectionId(string windowId);

        string GetWindowId(string connectionId);

        void OnConnect();

        void OnDisconnect(string connectionId);

        void Identify(string windowId, string connectionId);

        void HandleAckReceived(CommunicationIdentifier commId);

        void HandleAckSuccess(CommunicationIdentifier commId);

        void HandleNackFailure(CommunicationIdentifier commId, Nack nack);

        object RenderStatistics(TStatistics statistics);
    }
}
