namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess.Abstractions;

    public interface IOrderHistoryRepository : IReadWriteRepository<OrderHistory>
    {
        Task<OrderHistory> AttachAndAdd(OrderHistory orderHistory);
    }
}
