namespace Light.Easy.Web.Otelo.Messaging
{
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Messaging.State.Brand;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Store.DataAccess.Abstractions;
    using MassTransit;
    using System;
    using System.Threading.Tasks;

    public class PortfolioRequestConsumer : IConsumer<PortfolioRequest>
    {
        private readonly IBus bus;
        private readonly IBrandService brandService;

        public PortfolioRequestConsumer(IBus bus, IBrandService brandService)
        {
            this.bus = bus;
            this.brandService = brandService;
        }

        public async Task Consume(ConsumeContext<PortfolioRequest> context)
        {
            var brandRequestId = Guid.NewGuid();

            Console.WriteLine("otelo");
            await this.bus.Publish<IBrandRequestSended>(new
            {
                BrandRequestId = brandRequestId,
                BrandRequestListenerId = context.Message.ListenerId
            });

            var brandResponse = await this.brandService.GetByKey("otelo");

            await this.bus.Publish<IBrandResponseReceived>(new
            {
                BrandRequestId = brandRequestId,
                BrandRequestListenerId = context.Message.ListenerId,
                Brand = brandResponse
            });
        }
    }
}
