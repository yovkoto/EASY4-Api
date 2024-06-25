namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Domain.Services.Mapping;
    using System.Threading.Tasks;
    using System;
    using Light.Easy.Domain.Data.DTO;

    public interface IDigitalSignArchiveRepository : IReadWriteRepository<DigitalSignArchive>
    {
        Task<DigitalSignArchiveDTO> ModifyAsync(Guid orderId, Action<DigitalSignArchive> apply);

        Task<DigitalSignArchiveDTO> AutoAsync(DigitalSignArchiveDTO item);

        Task<DigitalSignArchiveDTO> Load(Guid orderId);
    }
}
