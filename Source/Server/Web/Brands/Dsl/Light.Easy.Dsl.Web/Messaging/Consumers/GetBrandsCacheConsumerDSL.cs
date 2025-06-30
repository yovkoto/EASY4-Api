namespace Light.Easy.Dsl.Web.Messaging.Consumers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.EPM.Domain;
    using MassTransit;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public class GetBrandsCacheConsumerDSLDefinition : BaseConsumerDefinition<GetBrandsCacheConsumerDSL>
    {
        public GetBrandsCacheConsumerDSLDefinition()
            : base("get-brand-cache-dsl")
        {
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

            // var data = this.storeWebService.GetBrandPortfolio(ContainerContext.Current.Configuration.AppKey);
            var dataFromExportBrands = context.Message.Brand;

            dataFromExportBrands.Filtered = true;
            await context.RespondAsync<IGetBrandsCacheResponse>(new
            {
                context.Message.CorrelationId,
                RequestId = context.Message.CorrelationId,
                ResponseBrandsCacheFromService = new GetBrandsCacheResponse
                {
                    Brand = dataFromExportBrands,
                    Brands = new List<BrandEPM>()
                },
            });
        }
    }
}
