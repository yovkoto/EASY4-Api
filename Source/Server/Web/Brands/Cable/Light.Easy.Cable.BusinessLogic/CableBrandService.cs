namespace Light.Easy.Cable.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.Web;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Cable.Domain.Request;
    using Light.Easy.Cable.Domain.Response;
    using Light.Easy.Web.Otelo.Domain.Response;
    using System.Threading.Tasks;

    public class CableBrandService : ICableService
    {
        readonly IBrandApiService brandApiService;
        readonly IStoreWebService storeWebService;
        readonly ICache cache;

        public CableBrandService(
            IBrandApiService brandApiService,
            IStoreWebService storeWebService,
            ICache cache)
        {
            this.brandApiService = brandApiService;
            this.storeWebService = storeWebService;
            this.cache = cache;
        }

        public async Task<BrandDTO> GetPortfolioAsync(OperationContext context)
        {
            BrandDTO brand = new BrandDTO() { Id = ContainerContext.Current.Configuration.AppKey };

            brand = await this.cache.GetObjectAsync<BrandDTO>(brand);

            if (brand == null)
            {
                brand = this.storeWebService.GetBrandPortfolio(ContainerContext.Current.Configuration.AppKey);

                var prod = this.brandApiService.Run<PortfolioResponse, PortfolioRoot>(this.PrepareRequest(new PortfolioRequest() { Operation = context }));

                await this.cache.SetObjectAsync(brand.Key, brand);
            }

            return brand;
        }

        public ApiPortfolio GetPortfolio(OperationContext context)
        {
            var prod = this.brandApiService.Run<PortfolioApiResponse, ApiPortfolio>(this.PrepareRequest(new PortfolioRequest() { Operation = context }));
            return prod.Data;
        }
        public ServiceAddresses GetAddress(OperationContext context)
        {
            var adr = this.brandApiService.Run<AddressResponse, ServiceAddresses>(this.PrepareRequest(new AddressRequest(context)));

            return adr.Data;
        }

        public Marketability GetMarketability(OperationContext context)
        {
            var adr = this.brandApiService.Run<MarketabilityResponse, Marketability>(this.PrepareRequest(new MarketabilityRequest(context)));

            return adr.Data;
        }

        public object GetAttachments(OperationContext context)
        {
            //return this.brandApiService.RunHttpClient(this.PrepareRequest(new AttachmentRequest(context)));
            var attachment = this.brandApiService.Run<ContractSummaryResponse, ContractSummary>(this.PrepareRequest(new AttachmentRequest(context)));
            return attachment.Data;
        }

        public DocumentDTO ContractSummary(OperationContext context)
        {
            var prod = this.brandApiService.Run<ContractSummaryResponse, ContractSummary>(this.PrepareRequest(new ContractSummaryRequest(context)));

            return new DocumentDTO();
        }

        /// <summary>
        /// Dummy method for further development
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        IApiRequest PrepareRequest(IApiRequest request)
        {
            return request;
        }

        public Task<ProcessDTO> GetCustomerAsync(OperationContext context)
        {
            throw new System.NotImplementedException();
        }
    }
}
