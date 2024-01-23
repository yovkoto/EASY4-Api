namespace Light.Easy.Tivano.Web.Messaging
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Messaging.Responses;
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using Light.Easy.Web.EPM.Domain;
    using MassTransit;
    using static Light.Easy.Domain.Common.Constants;

    public class PortfolioRequestConsumerDefinition : BaseConsumerDefinition<PortfolioRequestConsumer>
    {
        public PortfolioRequestConsumerDefinition()
            : base("get-brand-cache-tivano")
        {
        }
    }

    public class PortfolioRequestConsumer : IConsumer<PortfolioRequestHook>
    {
        public PortfolioRequestConsumer()
        {

        }

        public async Task Consume(ConsumeContext<PortfolioRequestHook> context)
        {
            await context.RespondAsync<PortfolioResponse>(new
            {
                context.Message.CorrelationId,
                RequestId = context.Message.CorrelationId,
                ResponseBrandsCacheFromService = new PortfolioBrand(BrandKeys.Tivano)
                {
                    Data = context.Message.Epm
                },
            });
        }
    }
}