namespace Light.Easy.Tivano.Web.Messaging
{
    using GreenPipes;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using Light.Easy.Web.EPM.Domain;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class GetBrandsCacheConsumerTivanoDefinition : MassTransit.Definition.ConsumerDefinition<GetBrandsCacheConsumerTivano>
    {
        const int RetryCount = 3;
        const int RetryInterval = 3_000;
        const int ThreadsCount = 3;

        public GetBrandsCacheConsumerTivanoDefinition()
        {
            this.EndpointName = "get-brand-cache-tivano";
            this.ConcurrentMessageLimit = ThreadsCount;
        }

        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<GetBrandsCacheConsumerTivano> consumerConfigurator)
        {
            endpointConfigurator.UseMessageRetry(r => r.Interval(RetryCount, RetryInterval));
            base.ConfigureConsumer(endpointConfigurator, consumerConfigurator);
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

