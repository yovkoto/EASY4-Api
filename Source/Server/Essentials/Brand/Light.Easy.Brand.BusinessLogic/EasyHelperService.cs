namespace Light.Easy.Brand.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Threading.Tasks;

    /// <summary>
    /// Author: sm.
    /// Will introduc global functions that are used on multiple locations.
    /// </summary>
    public class EasyHelperService : IEasyHelperService
    {
        private readonly IBrandApiService apiService;

        private readonly IBus bus;
        private readonly EasyContainer gate;
        private readonly ILogger<EasyHelperService> logger;

        public EasyHelperService(
            IBrandApiService apiService,
            IBus bus,
            IHttpContextAccessor httpContextAccessor,
            ILogger<EasyHelperService> logger)
        {
            this.apiService = apiService;

            this.bus = bus;
            this.gate = ContainerContext.Current.GetContainer(Light.Easy.Domain.Common.Constants.Containers.Gateway);
            this.logger = logger;
        }

        public async Task<IApiResponse<OrderDTO>> GetOrder(Guid orderID) =>
            await this.apiService.RunAsync<ApiResponse<OrderDTO>, OrderDTO>(new ApiRequest()
            {
                Url = NetPath.Combine(this.gate.Url, "booking/order/" + orderID),
                Method = HttpMethod.Get,
                NoBrandRelatedRequest = true,
                Headers = EasyPrincipal.GetAuthorization(EasyPrincipal.GetSystem()),
                Model = new OperationContext()
                {
                    Id = Guid.NewGuid(),
                    Model = new Light.Easy.Domain.Shared.Models.Base.BaseModel<Guid>()
                    {
                        Id = orderID
                    }
                }
            });

        public async Task<IApiResponse<OrderDTO>> AddDocumentsToOrderSysAsync(
            Guid orderId,
            List<DocumentDTO> documents) =>
        await this.apiService.RunAsync<ApiResponse<OrderDTO>, OrderDTO>(new ApiRequest()
        {
            Url = NetPath.Combine(this.gate.Url, "booking/adddocuments"),
            Method = HttpMethod.Post,
            NoBrandRelatedRequest = true,
            Headers = EasyPrincipal.GetAuthorization(EasyPrincipal.GetSystem()),
            Model = new OperationContext()
            {
                Id = orderId,
                Model = new OrderDocumentsDTO()
                {
                    Id = orderId,
                    Documents = documents
                }
            }
        });

        public async Task PublishOrderHistory(OrderHistoryDTO item)
        {
            var ktmToken = EasyPrincipal.GetTokenValueForSystemPrincipal();

            this.logger.LogInformation($"Helper Service: Publishing order history on bus, KTM token of sufficient length: {ktmToken.Length > 20}");

            await this.bus.Publish<IOrderHistoryRequest>(new { KTMToken = ktmToken, OrderHistory = item });
        }

        public async Task<IApiResponse<OrderDTO>> AddOrderHistory(OrderHistoryDTO item)
        => await this.apiService.RunAsync<ApiResponse<OrderDTO>, OrderDTO>(new ApiRequest()
        {
            Url = NetPath.Combine(this.gate.Url, "booking/order/history/"),
            Method = HttpMethod.Put,
            NoBrandRelatedRequest = true,
            Headers = EasyPrincipal.GetAuthorization(EasyPrincipal.GetSystem()),
            Model = new OperationContext()
            {
                Id = Guid.NewGuid(),
                Model = item
            }
        });

        public async Task SetOrderEposId(SetEposIdRequest item) => await this.apiService.RunAsync<ApiResponse<OrderDTO>, OrderDTO>(new ApiRequest()
        {
            Url = NetPath.Combine(this.gate.Url, "booking/setEposId"),
            Method = HttpMethod.Patch,
            NoBrandRelatedRequest = true,
            Headers = EasyPrincipal.GetAuthorization(EasyPrincipal.GetSystem()),
            Model = new OperationContext()
            {
                Id = Guid.NewGuid(),
                Model = item
            }
        });
    }
}
