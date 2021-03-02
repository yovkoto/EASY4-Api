using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Light.Easy.Brand.Abstractions;
using Light.Easy.Store.Web;
using MassTransit;

namespace Light.Easy.Web.Cable.Messaging
{
    public class PortfolioRequestConsumerInner : PortfolioRequestConsumer
    {
        public PortfolioRequestConsumerInner(IBus bus, IStoreWebService storeWebService, IBrandContainerService brandService) : base(bus, storeWebService, brandService) { }
    }
}
