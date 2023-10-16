namespace Light.Easy.Web.Vf.BusinessLogic
{
    using Booking.DataAccess.Abstractions;
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.Web;
    using MassTransit;
    using Microsoft.Extensions.Logging;

    public class VfBrandService : BaseService, IBrandContainerService
    {
        private readonly ICache cache;
        private readonly IStoreWebService storeWebService;
        private readonly IPortfolioService portfolioService;
        private readonly IBrandApiService brandApiService;
        private readonly ILogger logger;

        public VfBrandService(
            IBrandApiService brandApiService,
            IBookingService bookingService,
            IStoreWebService storeWebService, 
            ICache cache,
            IBus bus,
            ILogger logger) : base(brandApiService, bookingService, cache, bus)
        {
            this.storeWebService = storeWebService;
            this.cache = cache;
            this.logger = logger;
            this.portfolioService = new PortfolioService(this.storeWebService, this.brandApiService);
            this.dealerCache = new DealerCache(this.brandApiService, this.storeWebService, this.cache);
        }

        public async Task<OrderDTO> InitiateAsync(OperationContext context)
        {
            /*OrderInitiateDTO initiateOrder = context.Model as OrderInitiateDTO;
            ProcessDTO process = await this.bookingService.Initiate(initiateOrder.OrderId);

            await this.dealerCache.Init(context.Principal);
            OrderDTO currentOrder = process.Current;
            currentOrder.Customer = process.Customer;*/

            throw new NotImplementedException();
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
    }
}
