namespace Light.Easy.Web.Vf.Messaging
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Store.Web;
    using MassTransit;
    using Microsoft.Extensions.Logging;

    public class PortfolioRequestConsumerInner : PortfolioRequestConsumer
    {
        // IStoreWebService storeWebService;
        public PortfolioRequestConsumerInner(IBus bus, IStoreWebService storeWebService, IBrandContainerService brandService, ILogger<PortfolioRequestConsumer> logger)
            : base(bus, storeWebService, brandService, logger)
        {
        }
    }
}
