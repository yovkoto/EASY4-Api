namespace Light.Easy.Store.Web
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Shared.Context;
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
            this.Prepare(context);

            this.ListenerId = context.Message.ListenerId;

            Console.WriteLine("Consume Porfolio: " + ContainerContext.Current.Configuration.AppKey + " for (" + this.Principal.Identity.Name + ")" + context.Message.ListenerId);

            // respond to initiator
            await this.bus.Publish<IPortfolioRequestAccepted>(new
            {
                RequestId = ContainerContext.Current.Configuration.AppKey,
                ListenerId = context.Message.ListenerId
            });

            var res = await this.brandService.GetPortfolioAsync(context.Message.operation);

            await this.Respond(res);
        }

        public async Task Respond(BrandDTO data)
        {
            await this.bus.Publish<IPortfolioResponse>(new
            {
                RequestId = ContainerContext.Current.Configuration.AppKey,
                ListenerId = this.ListenerId,
                Portfolio = data
            });
        }
    }
}
