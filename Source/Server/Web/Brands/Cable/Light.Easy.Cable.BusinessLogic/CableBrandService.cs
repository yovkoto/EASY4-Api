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
    using System.Threading.Tasks;
    using System;
    using Light.Easy.Domain.Common.Enums;
    using MassTransit;
    using Light.Easy.Domain.Messaging.Services;
    using Newtonsoft.Json;
    using Light.Easy.Booking.DataAccess.Abstractions;

    public class CableBrandService : ICableService
    {
        readonly IBrandApiService brandApiService;
        readonly IStoreWebService storeWebService;
        readonly IBookingService bookingService;
        private readonly IBus bus;
        readonly ICache cache;
        private readonly JournalBusService journalService;

        public CableBrandService(IBrandApiService brandApiService,
            IStoreWebService storeWebService,
            IBus bus,
            IBookingService bookingService,
            ICache cache)
        {
            this.brandApiService = brandApiService;
            this.storeWebService = storeWebService;
            this.bookingService = bookingService;
            this.bus = bus;
            this.cache = cache;
            this.journalService = new JournalBusService(this.bus);
        }

        public async Task<BrandDTO> GetPortfolioAsync(OperationContext context)
        {
            BrandDTO brand = new BrandDTO() { Id = ContainerContext.Current.Configuration.AppKey };

            brand = await this.cache.GetObjectAsync<BrandDTO>(brand);

            if (brand == null)
            {
                brand = this.storeWebService.GetBrandPortfolio(ContainerContext.Current.Configuration.AppKey);

                var prod = this.brandApiService.Run<PortfolioResponse, PortfolioRoot>(this.PrepareRequest(new PortfolioRequest() { Operation = context }));

                await this.cache.SetObjectAsync(brand.Key, brand, (int)(DateTime.Today.AddHours(24) - DateTime.Now).TotalMinutes);
            }

            return brand;
        }

        public ApiPortfolio GetPortfolio(OperationContext context)
        {
            var prod = this.brandApiService.Run<PortfolioApiResponse, ApiPortfolio>(this.PrepareRequest(new PortfolioRequest() { Operation = context }));
            return prod.Data;
        }

        public LegacyResult GetAvailability(OperationContext context)
        {
            var prod = this.brandApiService.Run<LegacyResponse, LegacyResult>(this.PrepareRequest(context.Model as AvailabilityGetRequest));
            return prod.Data;
        }

        public LegacyResult PutAvailability(OperationContext context)
        {
            var prod = this.brandApiService.Run<LegacyResponse, LegacyResult>(this.PrepareRequest(context.Model as AvailabilityPutRequest));
            return prod.Data;
        }

        public ServiceAddresses GetAddress(OperationContextTyped<Easy.Domain.Shared.Models.Address> context)
        {
            var adr = this.brandApiService.Run<AddressResponse, ServiceAddresses>(this.PrepareRequest(new AddressRequest(context)));

            return adr.Data;
        }

        public OrderResponse GetOrdersId(OperationContext context)
        {
            var orders = this.brandApiService.Run<OrderResponseModel, OrderResponse>(this.PrepareRequest(new OrderRequest(context)));
            return orders.Data;
        }

        public IApiResponse<OrderResponse> GetDocuments(OperationContext context)
        {
            var documents = this.brandApiService
                .Run<OrderResponseModel, OrderResponse>(this.PrepareRequest(new OrderDocumentsRequest(context)));
            return documents;
        }

        public async Task<MarketablityResponseRaw> GetMarketability(OperationContext context)
        {
            var adr = this.brandApiService.Run<MarketabilityResponse, MarketablityResponseRaw>(this.PrepareRequest(new MarketabilityRequest(context)));

            return await Task.FromResult(adr.Data);
        }

        public DocumentDTO ContractSummary(OperationContext context)
        {
            var prod = this.brandApiService.Run<ContractSummaryResponse, Domain.Model.ContractSummary>(this.PrepareRequest(new ContractSummaryRequest(context)));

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

        public Task<ProcessDTO> GetCustomerAsync(OperationContext context) => throw new NotSupportedException(); // We dont have get customer for cable

        public Task PublishJournalAsync(Guid contextId,
          EasyPrincipal principal,
          ERequestState status,
          EJournalType type,
          string text)
        {
            return Task.Run(() =>
            {
                this.PublishJournal(contextId, principal, status, type, text);
            });
        }

        private void PublishJournal(Guid contextId,
            EasyPrincipal principal,
            ERequestState status,
            EJournalType type,
            string text)
        {

            this.journalService.Publish(principal, new Easy.Domain.Shared.Messaging.JournalBusRequest()
            {
                Username = principal.Username,
                Container = ContainerContext.Current.Configuration.AppKey,
                Status = status,
                OperationId = contextId,
                Type = type,
                Text = text
            });
        }

        public async Task<OrderStateResponseRaw> GetOrderState(OperationContext context)
        {
            var state = this.brandApiService.Run<OrderStateResponse, OrderStateResponseRaw>(this.PrepareRequest(new OrderStateRequest(context)));
     
            return await Task.FromResult(state.Data);
        }

        public async Task<OrderDTO> InitiateAsync(OperationContext context)
        {
            ProcessDTO process = context.Model as ProcessDTO;

            this.ValidateProcess(process, context.Principal);

            process = await this.bookingService.Auto(process);
        }

        public async Task<ContractDTO> ConfirmAsync(OperationContext context)
        {
            return null;
        }

        private void ValidateProcess(ProcessDTO process,
            EasyPrincipal user)
        {
            process.Created = DateTime.Now;
            process.Creator = user.Identity.Name;

            if (process.Orders != null)
            {
                process.Orders.ForEach(x =>
                {
                    x.Created = DateTime.Now;
                    x.Creator = user.Identity.Name;
                });
            }
        }
    }
}
