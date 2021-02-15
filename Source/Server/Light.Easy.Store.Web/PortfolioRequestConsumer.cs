namespace Light.Easy.Store.Web
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Store.DataAccess.Abstractions;
    using Light.Easy.Store.Web;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using MassTransit.Definition;
    using MassTransit.RabbitMqTransport;
    using RabbitMQ.Client;
    using System;
    using System.Threading.Tasks;

    public class PortfolioRequestConsumer : RequestConsumerAuto<BrandDTO>, IConsumer<IPortfolioRequest>
    {
        private readonly IBus bus;

        private readonly IStoreWebService storeWebService;
        private readonly IPortfolioService portfolioService;

        public PortfolioRequestConsumer(IBus bus, IStoreWebService storeWebService, IPortfolioService portfolioService)
        {
            this.bus = bus;
            this.portfolioService = portfolioService;
            this.storeWebService = storeWebService;
        }

        public async Task Consume(ConsumeContext<IPortfolioRequest> context)
        {
            var wrap = await EasyWrapper<BrandDTO>.RunAsync<BrandDTO>(() =>
            {
                this.Prepare(context);

                this.ListenerId = context.Message.ListenerId;

                Console.WriteLine("Consume Porfolio: " + ContainerContext.Current.Configuration.AppKey + " for (" + this.Principal.Identity.Name +")" + context.Message.ListenerId);

                this.bus.Publish<IPortfolioRequestAccepted>(new
                {
                    RequestId = ContainerContext.Current.Configuration.AppKey,
                    ListenerId = context.Message.ListenerId
                }).Wait();

                //if (ContainerContext.Current.Configuration.AppKey == "otelo")
                //{
                //    System.Threading.Thread.Sleep(1000);
                //}

                return this.portfolioService.Prepare(this.Principal);
            });

            wrap.Data.Id = ContainerContext.Current.Configuration.AppKey;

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
