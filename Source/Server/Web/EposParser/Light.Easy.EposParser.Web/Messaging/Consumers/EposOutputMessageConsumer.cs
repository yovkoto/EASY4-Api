namespace Light.Easy.EposParser.Web.Messaging.Consumers
{
    using System.Threading.Tasks;
    using Light.Easy.Epos.Domain.Messaging;
    using Light.Easy.EposParser.BusinessLogic.Abstractions;
    using Light.Easy.EposParser.Domain.Configuration;
    //using Light.Trustlight.Api.Brand.Parser2.Configuration;
    //using Light.Trustlight.Api.Brand.Parser2.Interfaces;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;

    public class EposOutputMessageConsumerDefinition : MassTransit.Definition.ConsumerDefinition<EposOutputMessageConsumer>
    {
        public EposOutputMessageConsumerDefinition(IOptionsMonitor<ParserSettings> options, ILogger<EposOutputMessageConsumerDefinition> logger)
        {
            // override the default endpoint name, for whatever reason
            this.EndpointName = "epos-parser-queue";

            logger.LogWarning("Workers:" + options.CurrentValue.Workers);

            // limit the number of messages consumed concurrently
            // this applies to the consumer only, not the endpoint; needs to be > 0
            this.ConcurrentMessageLimit = options.CurrentValue.Workers;
        }

        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<EposOutputMessageConsumer> consumerConfigurator) => base.ConfigureConsumer(endpointConfigurator, consumerConfigurator);
    }

    public class EposOutputMessageConsumer : IConsumer<IEposOutputMessage>
    {
        private readonly ILogger logger;
        private readonly IParserService parserService;

        public EposOutputMessageConsumer(ILogger<EposOutputMessageConsumer> logger, IParserService parserService)
        {
            this.logger = logger;
            this.parserService = parserService;
        }

        public async Task Consume(ConsumeContext<IEposOutputMessage> context)
        {
            this.logger.LogInformation($"Recieved Xml for parsing: FileName: {context.Message.FileName}, Error: {context.Message.HasError}, IsPdf: {context.Message.IsPdf}, OrderId: {context.Message.OrderId}");
            await this.parserService.Parse(context.Message);
        }
    }
}
