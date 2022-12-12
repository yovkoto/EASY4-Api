namespace Light.Easy.Web.Am.Api.Massaging.Consumers
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.AM.Domain.Messages;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class AccountGetConsumer : IConsumer<IAccountGetRequest>
    {
        private readonly ILogger logger;
        private readonly IAccountService accountService;
        public AccountGetConsumer(IAccountService accountService,
            ILogger<AccountCheckRmsConsumer> logger)
        {
            this.logger = logger;
            this.accountService = accountService;
        }

        public async Task Consume(ConsumeContext<IAccountGetRequest> context)
        {
            this.logger.LogInformation($"Get account: {context.Message.Void}");

            try
            {
                var a = this.accountService.GetByKey(context.Message.Void);

                await context.RespondAsync<IAccountGetResponse>(new
                {
                    CorrelationId = context.Message.CorrelationId,
                    Account = a
                });
            }
            catch (Exception ex)
            {
                this.logger.LogError($"Account get failed: { context.Message.CorrelationId}{ex.Message}/{ex}");
                throw;
            }
        }
    }
}
