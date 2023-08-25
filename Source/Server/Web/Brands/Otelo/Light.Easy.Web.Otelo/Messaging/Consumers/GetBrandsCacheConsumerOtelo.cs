namespace Light.Easy.Web.Otelo.Messaging.Consumers
{
    using GreenPipes;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Security;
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


    public class GetBrandsCacheConsumerOteloDefinition : MassTransit.Definition.ConsumerDefinition<GetBrandsCacheConsumerOtelo>
    {
        const int RetryCount = 3;
        const int RetryInterval = 3_000;
        const int ThreadsCount = 3;

        public GetBrandsCacheConsumerOteloDefinition()
        {
            this.EndpointName = "get-brand-cache-otelo";
            this.ConcurrentMessageLimit = ThreadsCount;
        }

        protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<GetBrandsCacheConsumerOtelo> consumerConfigurator)
        {
            endpointConfigurator.UseMessageRetry(r => r.Interval(RetryCount, RetryInterval));
            base.ConfigureConsumer(endpointConfigurator, consumerConfigurator);
        }
    }

    public class GetBrandsCacheConsumerOtelo : IConsumer<GetBrandsCacheRequest>
    {
        private readonly BrandCache brandCache;
        private DealerCache dealerCache;

        public GetBrandsCacheConsumerOtelo(BrandCache brandCache, IBrandApiService brandApiService, ICache cache, IStoreWebService storeWebService) 
        {
            this.brandCache = brandCache;
            this.dealerCache = new DealerCache(brandApiService, storeWebService, cache);
        }

        public async Task Consume(ConsumeContext<GetBrandsCacheRequest> context)
        {
            if (context.Message.Brand == null)
            {
                return;
            }

            var principal = EasyPrincipal.FromToken(context.Message.Token);
            await this.dealerCache.Init(principal);

            context.Message.Brand.Products.ForEach(p =>
            {
                p.Hardware = new List<ActivationProductSubJson>();

                var prod = this.dealerCache.tariffs.Where(x => x.Id == p.Id).FirstOrDefault();
                //1. most probably we dont need epm_Act_product_sub_service fopr otelo options at all 
                //2. check from where do we make a service mandatory in ui we only rely on m , mandatory no servicetypeId
                //3. gnereal idea is -> based on bookable-products we have HW info and tariffoptions so the idea is check if  we know any of these in the EPM
                //4. Availability old shit, MNP old shit not used 
            
            });


            var dataFromExportBrands = context.Message.Brand;

            dataFromExportBrands.Filtered = true;
            await context.RespondAsync<IGetBrandsCacheResponse>(new
            {
                context.Message.CorrelationId,
                RequestId = context.Message.CorrelationId,
                ResponseBrandsCacheFromService = new GetBrandsCacheResponse
                {
                    Brand = dataFromExportBrands,
                    Brands = new List<BrandEPM>(),
                },
            });
        }
    }
}
