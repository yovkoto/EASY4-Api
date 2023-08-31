namespace Light.Easy.Dsl.Web.Messaging.Consumers
{
    using GreenPipes;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.EPM.Domain;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class GetBrandsCacheConsumerDSLDefinition : MassTransit.Definition.ConsumerDefinition<GetBrandsCacheConsumerDSL>
    {
        const int RetryCount = 3;
        const int RetryInterval = 3_000;
        const int ThreadsCount = 3;

        public GetBrandsCacheConsumerDSLDefinition()
        {
            this.EndpointName = "get-brand-cache-dsl";
            this.ConcurrentMessageLimit = ThreadsCount;
        }

        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<GetBrandsCacheConsumerDSL> consumerConfigurator)
        {
            endpointConfigurator.UseMessageRetry(r => r.Interval(RetryCount, RetryInterval));
            base.ConfigureConsumer(endpointConfigurator, consumerConfigurator);
        }
    }

    public class GetBrandsCacheConsumerDSL : IConsumer<GetBrandsCacheRequest>
    {
        private readonly IStoreWebService storeWebService;


        public GetBrandsCacheConsumerDSL(IBrandApiService brandApiService, ICache cache, IStoreWebService storeWebService)
        {
            this.storeWebService = storeWebService;
        }

        public async Task Consume(ConsumeContext<GetBrandsCacheRequest> context)
        {
            if (context.Message.Brand == null)
            {
                return;
            }

            var data = this.storeWebService.GetBrandPortfolio(ContainerContext.Current.Configuration.AppKey);
            var dataFromExportBrands = data;

            dataFromExportBrands.Filtered = true;
            await context.RespondAsync<IGetBrandsCacheResponse>(new
            {
                context.Message.CorrelationId,
                RequestId = context.Message.CorrelationId,
                ResponseBrandsCacheFromService = new GetBrandsCacheResponse
                {
                    Brand = dataFromExportBrands,
                    Brands = new List<BrandDTO>(),
                },
            });
        }
    }
}
