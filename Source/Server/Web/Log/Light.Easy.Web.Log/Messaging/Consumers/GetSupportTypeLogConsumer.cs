namespace Light.Easy.Web.Log.Messaging.Consumers
{
    using System.Linq;
    using System.Threading.Tasks;
    using GreenPipes;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using MassTransit.Initializers;

    public class GetSupportTypesLogConsumerDefinition : MassTransit.Definition.ConsumerDefinition<GetSupportTypesLogConsumer>
    {
        const int RetryCount = 3;
        const int RetryInterval = 3_000;
        const int ThreadsCount = 3;

        public GetSupportTypesLogConsumerDefinition()
        {
            EndpointName = "get-support-types-log";
            ConcurrentMessageLimit = ThreadsCount;
        }

        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<GetSupportTypesLogConsumer> consumerConfigurator)
        {
            endpointConfigurator.UseMessageRetry(r => r.Interval(RetryCount, RetryInterval));

            base.ConfigureConsumer(endpointConfigurator, consumerConfigurator);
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
