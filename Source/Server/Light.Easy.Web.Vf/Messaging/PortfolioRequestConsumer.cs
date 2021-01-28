namespace Light.Easy.Web.Vf.Messaging
{
    using Light.Easy.Domain.Messaging.Requests;
    using Light.Easy.Domain.Messaging.State.Brand;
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
            var listenerId = context.Message.ListenerId;

            Console.WriteLine("vodafone");

            await this.bus.Publish<IBrandRequestSended>(new
            {
                BrandRequestId = brandRequestId,
                BrandRequestListenerId = listenerId
            });

            var brandResponse = await this.brandService.GetByKey("vf");

            await this.bus.Publish<IBrandResponseReceived>(new
            {
                BrandRequestId = brandRequestId,
                BrandRequestListenerId = listenerId,
                Brand = brandResponse
            });
        }
    }
}
