namespace Light.Easy.Web.Log.Messaging.Consumers
{
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using Light.Easy.Web.Log.Abstractions;
    using MassTransit;
    using MassTransit.Initializers;
    using System.Linq;
    using System.Threading.Tasks;

    public class GetSupportTypesLogConsumerDefinition : BaseConsumerDefinition<GetSupportTypesLogConsumer>
    {
        public GetSupportTypesLogConsumerDefinition()
            : base("get-support-types-log")
        {
        }
    }

    public class GetSupportTypesLogConsumer : IConsumer<GetTypesRequest>
    {
        private readonly IMonitoringRepository monitoringRepository;
        private readonly ILogJournalService journalService;

        public GetSupportTypesLogConsumer(IMonitoringRepository monitoringRepository, ILogJournalService journalService)
        {
            this.monitoringRepository = monitoringRepository;
            this.journalService = journalService;
        }

        public async Task Consume(ConsumeContext<GetTypesRequest> context)
        {
            var resMonitoringStatus = this.monitoringRepository.GetMonitoringStatuses();
            var resMonitoringTypes = this.monitoringRepository.GetMonitoringTypes();
            var journalTypes = this.journalService.GetJournalType();

            await context.RespondAsync<IGetSupportTypesResponse>(new
            {
                context.Message.CorrelationId,
                ResponseTypeFromService = new GetTypesResponse
                {
                    MonitoringStatusType = resMonitoringStatus.Select(x => new Easy.Domain.Shared.Models.ListBase<int>() { Id = x.Id, Name = x.Name }),
                    MonitoringType = resMonitoringTypes.Select(x => new Easy.Domain.Shared.Models.ListBase<int>() { Id = x.Id, Name = x.Name }),
                    JournalType = journalTypes.Select(x => new Easy.Domain.Shared.Models.ListBase<int> { Id = x.Id, Name = x.Name })
                }
            });
        }
    }
}
