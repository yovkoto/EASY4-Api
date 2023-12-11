namespace Light.Easy.EposParser.Web.Messaging.Consumers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using Light.Easy.Epos.Domain.Messaging;
    using Light.Easy.EposParser.BusinessLogic.Abstractions;
    using Light.Easy.EposParser.Domain.Configuration;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;

    public class EposOutputMessageConsumerDefinition : BaseConsumerDefinition<EposOutputMessageConsumer>
    {
        public EposOutputMessageConsumerDefinition(IOptionsMonitor<ParserSettings> options, ILogger<EposOutputMessageConsumerDefinition> logger)
             : base("epos-parser-queue", options.CurrentValue.Workers)
        {
            logger.LogWarning("Workers:" + options.CurrentValue.Workers);
        }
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
            await this.parserService.Parse(context.Message);
        }
    }
}
