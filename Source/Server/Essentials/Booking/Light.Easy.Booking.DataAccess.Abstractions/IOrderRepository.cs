namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IOrderRepository : IReadWriteRepository<Order>
    {
        Task<Order> AddDocuments(Guid orderId, string username, IList<Easy.Domain.Shared.Models.Document> documents);
    }
}
