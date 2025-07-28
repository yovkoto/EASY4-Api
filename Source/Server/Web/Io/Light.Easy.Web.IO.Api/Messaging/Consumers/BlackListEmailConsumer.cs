namespace Light.Easy.Web.IO.Api.Messaging.Consumers
{
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using Light.Easy.Web.IO.Abstractions;
    using Light.Easy.Web.IO.Domain.Models;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Threading.Tasks;

    public class GetEmailBlackListDefinition : BaseConsumerDefinition<BlackListEmailConsumer>
    {
        public GetEmailBlackListDefinition()
            : base("get-email-blacklist")
        {
        }
    }

    public class BlackListEmailConsumer : IConsumer<EmailBlackList>
    {
        private readonly IExchangeService exchangeService;
        private readonly ILogger logger;

        public BlackListEmailConsumer(IExchangeService exchangeService, ILogger<EmailBlackList> logger)
        {
            this.exchangeService = exchangeService;
            this.logger = logger;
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
