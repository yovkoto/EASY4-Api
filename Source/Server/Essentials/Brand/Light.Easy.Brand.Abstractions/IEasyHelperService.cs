namespace Light.Easy.Brand.Abstractions
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Models.DTO.Booking;

    public interface IEasyHelperService
    {
        Task<IApiResponse<OrderDTO>> AddDocumentsToOrderSysAsync(Guid orderId, string idnowOrderId, List<DocumentDTO> documents);

        Task PublishOrderHistory(OrderHistoryDTO history);

        Task<IApiResponse<OrderDTO>> AddOrderHistory(OrderHistoryDTO history);

        Task<IApiResponse<OrderDTO>> GetOrder(Guid orderID);
    }
}
