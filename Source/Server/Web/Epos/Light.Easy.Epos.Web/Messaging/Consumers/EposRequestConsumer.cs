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
    using Microsoft.Extensions.DependencyInjection;

    public class EposRequestConsumerDefinition : BaseConsumerDefinition<EposRequestConsumer>
    {
        public EposRequestConsumerDefinition(EposContextConfig context)
            : base(context.GetEndpoint())
        {
        }
    }

    public class EposRequestConsumer : IConsumer<IEposRequestMessage>
    {
        private readonly ILogger<EposRequestConsumer> logger;
        private readonly IEposClientService eposClientService;
        private readonly EposContext context;

        public EposRequestConsumer(
            IEposClientService eposClientService,
            ILogger<EposRequestConsumer> logger,
            EposContext context)
        {
            this.logger = logger;

            this.eposClientService = eposClientService;

            this.context = context;
        }

        public async Task Consume(ConsumeContext<IEposRequestMessage> context)
        {
            try
            {
                this.logger.LogInformation($"Epos [{this.context.UniqeClientId}] consumed id: {context.Message.FileId} name: {context.Message.Filename}");

                var binary = await context.Message.Xml.Value;

                await this.eposClientService.MakeRequest(binary, context.Message.FileId);

                await this.Consume(context);
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex.ToString());
            }
        }
    }
}
