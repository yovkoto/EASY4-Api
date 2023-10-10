namespace Light.Easy.Web.Log.Messaging.Consumers
{
    using System.Linq;
    using System.Threading.Tasks;
    using GreenPipes;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using Light.Easy.Web.Log.Abstractions;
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

        public GetSupportTypesLogConsumer(IMonitoringRepository monitoringRepository)
        {
            this.monitoringRepository = monitoringRepository;
        }

        public async Task Consume(ConsumeContext<GetTypesRequest> context)
        {
            var resMonitoringStatus = this.monitoringRepository.GetMonitoringStatuses();
            var resMonitoringTypes = this.monitoringRepository.GetMonitoringTypes();

            await context.RespondAsync<IGetSupportTypesResponse>(new
            {
                context.Message.CorrelationId,
                ResponseTypeFromService = new GetTypesResponse
                {
                    MonitoringStatusType = resMonitoringStatus.Select(x => new Easy.Domain.Shared.Models.ListBase<int>() { Id = x.Id, Name = x.Name }),
                    MonitoringType = resMonitoringTypes.Select(x => new Easy.Domain.Shared.Models.ListBase<int>() { Id = x.Id, Name = x.Name })
                }
            });
        }
    }
}
