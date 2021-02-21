using Light.Easy.Brand.Abstractions;
using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Shared.Context;
using Light.Easy.Store.DataAccess.Abstractions;
using Light.Easy.Store.Web;
using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace Light.Easy.Web.Otelo.BusinessLogic
{
    public class PortfolioService : IPortfolioService
    {
        IStoreWebService storeWebService;

        public PortfolioService(IStoreWebService storeWebService) {
            this.storeWebService = storeWebService;
        }

        public BrandDTO Prepare(IPrincipal principal)
        {
            var brandResponse = this.storeWebService.GetBrandPortfolio(ContainerContext.Current.Configuration.AppKey);

            this.Apply(brandResponse);

            return brandResponse;
        }

        public BrandDTO Apply(BrandDTO portfolio) {
            return portfolio;
        }
    }
}
