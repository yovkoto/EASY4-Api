namespace Light.Easy.Web.Vf.BusinessLogic
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.Web;

    public class VfBrandService : IBrandContainerService
    {
        private readonly ICache cache;
        private readonly IStoreWebService storeWebService;
        private readonly IPortfolioService portfolioService;
        private readonly IBrandApiService brandApiService;

        public VfBrandService(IStoreWebService storeWebService, ICache cache)
        {
            //this.portfolioService = new PortfolioService(this.storeWebService, this.brandApiService);
            this.storeWebService = storeWebService;
            this.cache = cache;
        }

        public Task<ContractDTO> ConfirmAsync(OperationContext context) => throw new NotImplementedException();

        public Task<ProcessDTO> GetCustomerAsync(OperationContext context) => throw new NotImplementedException();

        public async Task<BrandDTO> GetPortfolioAsync(OperationContext context)
        {
            BrandDTO brand = new BrandDTO() { Id = ContainerContext.Current.Configuration.AppKey };

            brand = await this.cache.GetObjectAsync<BrandDTO>(brand);

            if (brand == null)
            {
                brand = this.storeWebService.GetBrandPortfolio(ContainerContext.Current.Configuration.AppKey);
                await this.cache.SetObjectAsync(brand.Key, brand, (int)(DateTime.Today.AddHours(24) - DateTime.Now).TotalMinutes);
            }

            return brand;
        }

        public Task<OrderDTO> InitiateAsync(OperationContext context) => throw new NotImplementedException();
    }
}
