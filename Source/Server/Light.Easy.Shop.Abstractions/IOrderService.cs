namespace Light.Easy.Shop.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Shop.Domain;
    using Light.Easy.Shop.Domain.DTO;
    using Light.Easy.Shop.Domain.Enums;
    using Light.Easy.Shop.Domain.Filter;
    using Light.Easy.Shop.Domain.RequestModels;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IOrderService : IReadWriteService<ShopOrderDTO>
    {
        Task<IEnumerable<ShopOrderDTO>> GetByVoid(string _void);
        Task<Order> GetById(int id);
        Task<ShopOrderDTO> ChangeOrderStatus(int id, ChangeOrderStatusRequest model);
        Task<OrderFilterResponse> Filter(OrderFilterCriteria model);
        Task<OrderFilterResponse> PrepareFilterData(OrderFilterResponse model);
    }
}
