using Light.Easy.Booking.Domain;
using Light.Easy.Domain.DataAccess.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Light.Easy.Booking.DataAccess.Abstractions
{
    public interface IDocumentRepository : IReadWriteRepository<Document, Guid>
    {
        Task<Document> GetByName(string name);
    }
}