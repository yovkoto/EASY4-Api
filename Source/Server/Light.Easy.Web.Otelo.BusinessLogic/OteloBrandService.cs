using Light.Easy.Brand.Abstractions;
using Light.Easy.Brand.BusinessLogic;
using Light.Easy.Brand.Domain;
using Light.Easy.Domain.Abstractions;
using Light.Easy.Domain.Common;
using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Security;
using Light.Easy.Domain.Shared.Context;
using Light.Easy.Store.DataAccess.Abstractions;
using Light.Easy.Store.Web;
using Light.Easy.Web.Otelo.Domain.Model;
using Light.Easy.Web.Otelo.Domain.Request;
using Light.Easy.Web.Otelo.Domain.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.BusinessLogic
{
    public class OteloBrandService : IBrandContainerService
    {
        IBrandApiService brandApiService;
        IStoreWebService storeWebService;
        ICache cache;

        AuthTokenRepository tokenRepository;

        public OteloBrandService(IBrandApiService brandApiService,
            IStoreWebService storeWebService,
            ICache cache) {
            this.brandApiService = brandApiService;
            this.storeWebService = storeWebService;
            this.cache = cache;

            this.tokenRepository = new AuthTokenRepository(this.brandApiService, this.cache);
        }

        public BrandDTO GetPortfolio(EasyPrincipal principal) {
            var prodEpm = this.storeWebService.GetBrandPortfolio(ContainerContext.Current.Configuration.AppKey);

            var prodRemotePUC = this.brandApiService.Run<PortfolioResponse, IEnumerable<Tariff>>(new PortfolioRequest(Constants.Otelo.Markets.Credit) { });

            var prodRemotePUA = this.brandApiService.Run<PortfolioResponse, IEnumerable<Tariff>>(new PortfolioRequest(Constants.Otelo.Markets.Credit) { });

            var promotions = this.brandApiService.Run<PromotionsResponse, IEnumerable<Promotion>> (new PromotionsRequest(Constants.Otelo.Markets.Credit, principal.vodafoneId) { });

            return prodEpm;
        }

        public Customer GetCustomer(EasyPrincipal principal, CustomerLogin login) {
            Customer c = new Customer();
            tokenRepository.Get(principal, login);

            return c;
        }
    }
}
