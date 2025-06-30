namespace Light.Easy.Brand.Abstractions
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Models.DTO.Booking;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IEasyHelperService
    {
        Task<IApiResponse<OrderDTO>> AddDocumentsToOrderSysAsync(Guid orderId, List<DocumentDTO> documents);

        Task PublishOrderHistory(OrderHistoryDTO history);

        Task<IApiResponse<OrderDTO>> AddOrderHistory(OrderHistoryDTO history);

        Task<IApiResponse<OrderDTO>> GetOrder(Guid orderID);

        Task SetOrderEposId(SetEposIdRequest request);
    }
}
