namespace Light.Easy.Web.IO.Api.Messaging.Consumers
{
    using System;
    using System.Threading.Tasks;
    using GreenPipes;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Web.IO.Abstractions;
    using Light.Easy.Web.IO.Domain.Messages;
    using Light.Easy.Web.IO.Domain.Models;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using Microsoft.Extensions.Logging;

    public class GetEmailBlackListDefinition : MassTransit.Definition.ConsumerDefinition<BlackListEmailConsumer>
    {
        private const int RetryCount = 3;
        private const int RetryInterval = 3_000;

        public GetEmailBlackListDefinition()
        {
            this.EndpointName = "get-email-blacklist";
        }

        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<BlackListEmailConsumer> consumerConfigurator)
        {
            endpointConfigurator.UseMessageRetry(r => r.Interval(RetryCount, RetryInterval));

            base.ConfigureConsumer(endpointConfigurator, consumerConfigurator);
        }
    }

    public class BlackListEmailConsumer : IConsumer<EmailBlackList>
    {
        private readonly IExchangeService exchangeService;
        private readonly ILogger logger;
        private readonly IBus bus;

        public BlackListEmailConsumer(IExchangeService exchangeService, ILogger<EmailBlackList> logger, IBus bus)
        {
            this.exchangeService = exchangeService;
            this.logger = logger;
            this.bus = bus;
        }

        public async Task Consume(ConsumeContext<EmailBlackList> context)
        {
            try
            {
                var emailBlackList = this.exchangeService.EmailValidator(context.Message.Email);

                await context.RespondAsync<IBlobList>(emailBlackList);
            }
            catch (Exception)
            {
                this.logger.LogError("Unable to validate email!");
                throw;
            }
        }
    }
}
