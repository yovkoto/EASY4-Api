namespace Light.Easy.Web.Otelo.Messaging
{
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Store.Web;
    using MassTransit;
    using MassTransit.ConsumeConfigurators;
    using MassTransit.Definition;
    using MassTransit.RabbitMqTransport;
    using RabbitMQ.Client;
    using System;
    using System.Threading.Tasks;

    public class PortfolioRequestConsumer : IConsumer<PortfolioRequest>
    {
        private readonly IBus bus;
        private readonly IStoreWebService storeWebService;

        public PortfolioRequestConsumer(IBus bus, IStoreWebService storeWebService)
        {
            this.bus = bus;
            this.storeWebService = storeWebService;
        }

        public async Task Consume(ConsumeContext<PortfolioRequest> context)
        {
            var brandRequestId = Guid.NewGuid();

            //Console.WriteLine("otelo");
            await this.bus.Publish<IRequestSended>(new
            {
                BrandRequestId = brandRequestId,
                BrandRequestListenerId = context.Message.ListenerId
            });

            var brandResponse = this.storeWebService.GetBrandPortfolio(ContainerContext.Current.Configuration.AppKey); //await this.brandService.GetByKey("otelo");

            await this.bus.Publish<IResponseReceived>(new
            {
                BrandRequestId = brandRequestId,
                BrandRequestListenerId = context.Message.ListenerId,
                Brand = brandResponse
            });
        }
    }
}
