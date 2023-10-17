namespace Light.Easy.Web.Vf.BusinessLogic
{
    using Booking.DataAccess.Abstractions;
    using Domain.Model;
    using Easy.Domain.Common.Enums;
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
    using System.Linq;
    using Light.Easy.Domain.Shared.Models;

    public class VfBrandService : BaseService, IBrandContainerService
    {
        private readonly IStoreWebService storeWebService;
        private readonly IPortfolioService portfolioService;
        private readonly ILogger<VfBrandService> logger;

        public VfBrandService(
            IBrandApiService brandApiService,
            IStoreWebService storeWebService,
            IBookingService bookingService,
            ICache cache,
            IBus bus,
            ILogger<VfBrandService> logger)
            : base(brandApiService, bookingService, cache, bus)
        {
            this.storeWebService = storeWebService;
            this.logger = logger;
            this.portfolioService = new PortfolioService(this.storeWebService, this.brandApiService);
            this.dealerCache = new DealerCache(this.brandApiService, this.storeWebService, this.cache);
        }

        public async Task<OrderDTO> InitiateAsync(OperationContext context)
        {
            OrderInitiateDTO initiateOrder = context.Model as OrderInitiateDTO;
            ProcessDTO process = await this.bookingService.Initiate(initiateOrder.OrderId);

            await this.dealerCache.Init(context.Principal);
            OrderDTO currentOrder = process.Current;
            currentOrder.Customer = process.Customer;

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

        /*private IApiResponse<> ActivationIntiate(OperationContext operation)
        {
            OrderDTO data = operation.Model as OrderDTO;
            if (data.ActivationType != EActivationType.updateContract
                && data.ActivationType != EActivationType.belatedPorting
                && data.ActivationType != EActivationType.bookService
                && data.ActivationType != EActivationType.removeService)
            {
                return null;
            }

            Task<AuthToken> tokenResult = this.tokenRepository.Get(operation.Clone(new CustomerLogin { Username = data.Config.First().Msisdn }));
            tokenResult.Wait();
            AuthToken token = tokenResult.Result;

            return null;
        }*/
    }
}
