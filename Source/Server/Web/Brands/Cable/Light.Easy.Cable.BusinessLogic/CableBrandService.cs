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
    using Microsoft.Extensions.Logging;
    using Light.Easy.Domain.Shared.Error;
    using static Light.Easy.Domain.Common.Constants;
    using Light.Easy.Domain.Messaging.Abstractions;
    using System.Linq;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using MassTransit;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Messaging.Services;
    using AutoMapper;
    using System.Collections.Generic;
    using Microsoft.AspNetCore.Http;
    using System.Security.Claims;
    using Newtonsoft.Json;
    using static Light.Easy.Cable.Domain.Model.OrderBase;

    public class CableBrandService : ICableService
    {
        readonly IBrandApiService brandApiService;
        readonly IStoreWebService storeWebService;
        private readonly IBus bus;
        readonly ICache cache;
        private readonly ILogger<CableBrandService> logger;
        private readonly JournalBusService journalService;

        public CableBrandService(IBrandApiService brandApiService,
            IStoreWebService storeWebService,
            IBus bus,
            ICache cache,
            ILogger<CableBrandService> logger)
        {
            this.brandApiService = brandApiService;
            this.storeWebService = storeWebService;
            this.bus = bus;
            this.cache = cache;
            this.logger = logger;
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

                await this.cache.SetObjectAsync(brand.Key, brand);
            }

            return brand;
        }

        public ApiPortfolio GetPortfolio(OperationContext context)
        {
            var prod = this.brandApiService.Run<PortfolioApiResponse, ApiPortfolio>(this.PrepareRequest(new PortfolioRequest() { Operation = context }));
            return prod.Data;
        }
        public ServiceAddresses GetAddress(OperationContextTyped<Easy.Domain.Shared.Models.Address> context)
        {
            var adr = this.brandApiService.Run<AddressResponse, ServiceAddresses>(this.PrepareRequest(new AddressRequest(context)));

            return adr.Data;
        }
        public OrderResponse GetOrdersId(OperationContextTyped<ProcessDTO> context)
        {
            context.Unwrap();
            var orderBase = new OrderBase()
            {
                order = JsonConvert.DeserializeObject<Domain.Model.OrderBase.Order>(context.model.Orders[0].SupportData.ToString())
            };

            var orders = this.brandApiService.Run<OrderResponseModel, OrderResponse>(new OrderRequest(new OperationContext() { Model = orderBase }));
            return orders.Data;
        }
        public IApiResponse<OrderResponse> GetDocuments(OperationContextTyped<ProcessDTO> context)
        {
            context.Unwrap();
            var orderBase = new OrderBase()
            {
                order = JsonConvert.DeserializeObject<Domain.Model.OrderBase.Order>(context.model.Orders[0].SupportData.ToString())
            };
            var documents = this.brandApiService.Run<OrderResponseModel, OrderResponse>(new OrderDocumentsRequest(new OperationContext() { Model = orderBase }));
            return documents;
        }

        public Marketability GetMarketability(OperationContext context)
        {
            var adr = this.brandApiService.Run<MarketabilityResponse, Marketability>(this.PrepareRequest(new MarketabilityRequest(context)));

            return adr.Data;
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
    }
}
