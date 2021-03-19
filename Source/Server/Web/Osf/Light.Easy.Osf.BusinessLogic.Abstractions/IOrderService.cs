namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using System.Threading.Tasks;

    public interface IOrderService
    {
        Task<bool> MakeOrder(OperationContext context);

        Task<OrderDTO> UpdateOrder(OrderDTO order);
    }
}
