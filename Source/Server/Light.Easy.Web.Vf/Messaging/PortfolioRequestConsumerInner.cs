using Light.Easy.Brand.Abstractions;
using Light.Easy.Domain.Data.DTO;
using Light.Easy.Store.DataAccess.Abstractions;
using Light.Easy.Store.Web;
using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Light.Easy.Web.Vf.Messaging
{
    public class PortfolioRequestConsumerInner : PortfolioRequestConsumer
    {
        //IStoreWebService storeWebService;

        public PortfolioRequestConsumerInner(IBus bus, IStoreWebService storeWebService, IBrandContainerService brandService) : base(bus, storeWebService, brandService) { }
    }
}
