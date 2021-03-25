namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using System;

    public interface IOrderRepository : IReadWriteRepository<Order, Guid>
    {
        Order AddDocument(Guid orderId, Easy.Domain.Shared.Models.Document document);
    }
}
