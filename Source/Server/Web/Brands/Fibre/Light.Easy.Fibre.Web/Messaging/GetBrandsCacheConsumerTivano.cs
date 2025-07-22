namespace Light.Easy.Fibre.Web.Messaging
{
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using Light.Easy.Web.EPM.Domain;
    using MassTransit;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public class GetBrandsCacheConsumerTivanoDefinition : BaseConsumerDefinition<GetBrandsCacheConsumerTivano>
    {
        public GetBrandsCacheConsumerTivanoDefinition()
            : base("get-brand-cache-tivano")
        {
        }
    }

    public class GetBrandsCacheConsumerTivano : IConsumer<GetBrandsCacheRequest>
    {
        public GetBrandsCacheConsumerTivano()
        {

        }

        public async Task Consume(ConsumeContext<GetBrandsCacheRequest> context)
        {
            if (context.Message.VoId == null || context.Message.Brand == null)
            {
                return;
            }

            context.Message.Brand.Filtered = true;

            await context.RespondAsync<IGetBrandsCacheResponse>(new
            {
                context.Message.CorrelationId,
                RequestId = context.Message.CorrelationId,
                ResponseBrandsCacheFromService = new GetBrandsCacheResponse
                {
                    Brand = context.Message.Brand,
                    Brands = new List<BrandEPM>()
                },
            });
        }
    }
}

