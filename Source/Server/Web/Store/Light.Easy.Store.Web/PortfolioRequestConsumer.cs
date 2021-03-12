namespace Light.Easy.Store.Web
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Domain.Shared.Utils;
    using MassTransit;
    using System;
    using System.Threading.Tasks;

    public class PortfolioRequestConsumer : RequestConsumerAuto<BrandDTO>, IConsumer<IPortfolioRequest>
    {
        private readonly IBus bus;

        private readonly IStoreWebService storeWebService;
        private readonly IBrandContainerService brandService;

        public PortfolioRequestConsumer(IBus bus, 
            IStoreWebService storeWebService, 
            IBrandContainerService brandService)
        {
            this.bus = bus;
            this.brandService = brandService;
            this.storeWebService = storeWebService;
        }

        public async Task Consume(ConsumeContext<IPortfolioRequest> context)
        {
            var wrap = await EasyWrapper<BrandDTO>.RunAsync<BrandDTO>(() =>
            {
                this.Prepare(context);

                this.ListenerId = context.Message.ListenerId;

                Console.WriteLine("Consume Porfolio: " + ContainerContext.Current.Configuration.AppKey + " for (" + this.Principal.Identity.Name +")" + context.Message.ListenerId);

                // respond to initiator
                this.bus.Publish<IPortfolioRequestAccepted>(new
                {
                    RequestId = ContainerContext.Current.Configuration.AppKey,
                    ListenerId = context.Message.ListenerId
                }).Wait();

                BrandDTO res = null;
                Task.Run(async () =>
                {
                    return await this.brandService.GetPortfolioAsync(context.Message.operation);
                }).Wait();

                return res;
                
            });

            wrap.Data.id = ContainerContext.Current.Configuration.AppKey;

            await this.Respond(wrap.Data);
        }

        public async Task Respond(BrandDTO data) {
            await this.bus.Publish<IPortfolioResponse>(new
            {
                RequestId = ContainerContext.Current.Configuration.AppKey,
                ListenerId = this.ListenerId,
                Portfolio = data
            });
        }
    }
}
