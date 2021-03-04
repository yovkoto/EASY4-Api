namespace Light.Easy.Web.Vf.Messaging
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Store.Web;
    using MassTransit;

    public class PortfolioRequestConsumerInner : PortfolioRequestConsumer
    {
        //IStoreWebService storeWebService;

        public PortfolioRequestConsumerInner(IBus bus, IStoreWebService storeWebService, IBrandContainerService brandService) : base(bus, storeWebService, brandService) { }
    }
}
