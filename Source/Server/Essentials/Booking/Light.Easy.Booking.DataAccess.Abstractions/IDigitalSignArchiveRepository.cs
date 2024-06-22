namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Domain.Services.Mapping;
    using System.Threading.Tasks;
    using System;

    public interface IDigitalSignArchiveRepository : IReadWriteRepository<DigitalSignArchive>
    {
        Task<DigitalSignArchiveDTO> Modify(Guid orderId, Action<DigitalSignArchive> apply);

        Task<DigitalSignArchiveDTO> Auto(DigitalSignArchiveDTO item);
    }
}
