namespace Light.Easy.Srg.Web.Hubs.Base
{
    public interface IHubSender<TStatisticsTracker, TStatistics> : IHubSenderBase
        where TStatistics: StatisticsBase
        where TStatisticsTracker : StatisticsTrackerBase<TStatistics>
    {
        TStatisticsTracker StatisticsTracker { get; }
        object RenderStatistics(TStatistics statistics);
    }
}
