namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;

    public interface IDocumentRepository : IReadWriteRepository<Document, Guid>
    {
        Task<Document> GetByName(string name);
    }
}