namespace Light.Easy.EposParser.Web.Messaging.Consumers
{
    using Light.Easy.Epos.Domain.Messaging;
    using Light.Easy.EposParser.Domain.Configuration;
    //using Light.Trustlight.Api.Brand.Parser2.Configuration;
    //using Light.Trustlight.Api.Brand.Parser2.Interfaces;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using System.Threading.Tasks;

    public class EposOutputMessageConsumerDefinition : MassTransit.Definition.ConsumerDefinition<EposOutputMessageConsumer>
    {
        public EposOutputMessageConsumerDefinition(IOptionsMonitor<ParserSettings> options, ILogger<EposOutputMessageConsumerDefinition> logger)
        {
            // override the default endpoint name, for whatever reason
            EndpointName = "epos-parser-queue";

            logger.LogWarning("Workers:" + options.CurrentValue.Workers);

            // limit the number of messages consumed concurrently
            // this applies to the consumer only, not the endpoint; needs to be > 0
            ConcurrentMessageLimit = options.CurrentValue.Workers;
        }

        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<EposOutputMessageConsumer> consumerConfigurator) => base.ConfigureConsumer(endpointConfigurator, consumerConfigurator);
    }

    public class EposOutputMessageConsumer : IConsumer<IEposOutputMessage>
    {
        //public static int ParserThreadId;

        //private readonly IWrapperArchive archive;
        private readonly ILogger logger;

        public EposOutputMessageConsumer(ILogger<EposOutputMessageConsumer> logger) // IWrapperArchive archive,
        {
            //this.archive = archive;
            this.logger = logger;
        }

        public async Task Consume(ConsumeContext<IEposOutputMessage> context)
        {
            //Interlocked.Increment(ref EposOutputMessageConsumer.ParserThreadId);

            //Thread.CurrentThread.Name = "Worker" + EposOutputMessageConsumer.ParserThreadId;
            this.logger.LogTrace($"Recieved EposOutputMessage: FileName: {context.Message.FileName}, Error: {context.Message.HasError}, IsPdf: {context.Message.IsPdf}, OrderId: {context.Message.OrderId}");

            this.logger.LogTrace($"Xml: {System.Text.Encoding.UTF8.GetString(await context.Message.Xml.Value)}");
            //archive.Run(context.Message);

            //Interlocked.Decrement(ref Program.ParserThreadId);

            //return Task.CompletedTask;
        }
    }
}
