namespace Light.Easy.Shop.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Shop.Domain.DTO;
    using Light.Easy.Shop.Domain.Enums;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IOrderService : IReadWriteService<OrderDTO>
    {
        Task<IEnumerable<OrderDTO>> GetByVoid(string _void);
        Task ChangeOrderStatus(int id, OrderStatus statusId);
    }
}
