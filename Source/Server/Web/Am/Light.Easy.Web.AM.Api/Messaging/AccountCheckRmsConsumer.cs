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

    public class AccountCheckRmsConsumer : IConsumer<IAccountCheckRmsRequest>
    {
        private readonly ILogger logger;
        private readonly IAccountService accountService;

        public AccountCheckRmsConsumer(IAccountService accountService,
            ILogger<AccountCheckRmsConsumer> logger)
        {
            this.logger = logger;
            this.accountService = accountService;
        }

        public async Task Consume(ConsumeContext<IAccountCheckRmsRequest> context)
        {
            this.logger.LogInformation($"LoadBasket MessageId: {context.MessageId}");
            List<ProductDTO> products = new List<ProductDTO>();
            var keyNotFound = String.Empty;
            try
            {
                await context.RespondAsync<IAccountCheckRmsResponse>(new
                {
                    CorrelationId = context.Message.CorrelationId,
                    Products = products
                });
            }
            catch (Exception ex)
            {
                this.logger.LogError($"Account check rms failed: { context.Message.CorrelationId}{ex.Message}/{ex}");
                throw;
            }
        }
    }
}
