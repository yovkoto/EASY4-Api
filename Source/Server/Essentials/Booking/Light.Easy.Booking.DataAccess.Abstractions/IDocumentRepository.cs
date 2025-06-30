namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using System.Threading.Tasks;

    public interface IDocumentRepository : IReadWriteRepository<Document>
    {
        Task<Document> GetByName(string name);
    }
}