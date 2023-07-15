namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess.Abstractions;

    public interface IOrderRepository : IReadWriteRepository<Order>
    {
        Task<Order> AddDocument(Guid orderId, string username, Easy.Domain.Shared.Models.Document document);
    }
}
