namespace Light.Easy.Epos.Web.Messaging.Consumers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Configuration;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using StackExchange.Redis.Extensions.Core.Abstractions;

    public class EposRequestConsumerDefinition : BaseConsumerDefinition<EposRequestConsumer>
    {
        public EposRequestConsumerDefinition(EposContext context)
            : base(context.Endpoint)
        {
        }
    }

    public class EposRequestConsumer : IConsumer<IEposRequestMessage>
    {
        private readonly ILogger<EposRequestConsumer> logger;
        private readonly IEposClientService eposClientService;

        public EposRequestConsumer(
            IBus bus,
            ICache cache,
            IEposClientService eposClientService,
            ILogger<EposRequestConsumer> logger,
            EposContext context)
        {
            this.logger = logger;

            this.eposClientService = eposClientService;
        }

        public async Task Consume(ConsumeContext<IEposRequestMessage> context)
        {
            this.logger.LogInformation("Consumed ");

            eposClientService.MakeRequest();

            await this.Consume(context);
        }
    }
}
