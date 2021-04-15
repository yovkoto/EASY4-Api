namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using System;
    using System.Threading.Tasks;

    public interface IOrderRepository : IReadWriteRepository<Order, Guid>
    {
        Task<Order> AddDocument(Guid orderId, string username, Easy.Domain.Shared.Models.Document document);

        Task<Order> GetEntityAsync(Guid orderId);
    }
}
