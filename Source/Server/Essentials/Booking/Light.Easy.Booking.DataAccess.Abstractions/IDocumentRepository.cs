namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess.Abstractions;

    public interface IDocumentRepository : IReadWriteRepository<Document>
    {
        Task<Document> GetByName(string name);
    }
}