namespace Light.Easy.Shop.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Shop.Domain.DTO;
    using Light.Easy.Shop.Domain.Enums;
    using Light.Easy.Shop.Domain.Filter;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IOrderService : IReadWriteService<ShopOrderDTO>
    {
        Task<IEnumerable<ShopOrderDTO>> GetByVoid(string _void);
        Task ChangeOrderStatus(int id, OrderStatus statusId);
        Task<OrderFilterResponse> Filter(OrderFilterCriteria model);
        Task<OrderFilterResponse> PrepareFilterData(OrderFilterResponse model);
    }
}
