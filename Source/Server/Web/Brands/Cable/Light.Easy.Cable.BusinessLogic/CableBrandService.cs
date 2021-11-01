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
    using System;
    using Light.Easy.Booking.DataAccess.Abstractions;

    public class CableBrandService : ICableService
    {
        readonly IBrandApiService brandApiService;
        readonly IStoreWebService storeWebService;
        private readonly IBookingService bookingService;
        readonly ICache cache;

        public CableBrandService(
            IBrandApiService brandApiService,
            IStoreWebService storeWebService,
            IBookingService bookingService,
            ICache cache)
        {
            this.brandApiService = brandApiService;
            this.storeWebService = storeWebService;
            this.bookingService = bookingService;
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

        public Task<ProcessDTO> GetCustomerAsync(OperationContext context) => throw new System.NotSupportedException(); // We dont have get customer for cable

        public async Task<OrderDTO> InitiateAsync(OperationContext context) 
        {
            ProcessDTO process = context.Model as ProcessDTO;

            this.ValidateProcess(process, context.Principal);

            process = await this.bookingService.Auto(process);

            OrderDTO model = (context.Model as ProcessDTO).Orders[0];

            // await this.dealerCache.Init(context.Principal);

            OrderDTO currentOrder = process.Orders[0]; //await this.bookingService.GetOrderAsync(model.id);


            return null; // TODO implement
        }

        public Task<ContractDTO> ConfirmAsync(OperationContext context) => throw new System.NotImplementedException(); // TODO implement

        private void ValidateProcess(ProcessDTO process, EasyPrincipal principal) => throw new NotImplementedException(); // TODO implement
    }
}
