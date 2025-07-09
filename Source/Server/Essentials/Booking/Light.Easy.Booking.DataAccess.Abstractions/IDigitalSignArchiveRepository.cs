namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.DataAccess.Abstractions;

    public interface IDigitalSignArchiveRepository : IReadWriteRepository<DigitalSignArchive>
    {
        Task<DigitalSignArchiveDTO> ModifyAsync(Guid orderId, string idnowOrderId, Action<DigitalSignArchive> apply);

        Task<DigitalSignArchiveDTO> AutoAsync(DigitalSignArchiveDTO item);

        Task<DigitalSignArchiveDTO> Load(Guid orderId);

        Task<DigitalSignArchiveDTO> Last(Guid orderId);

        Task<DigitalSignArchive> GetByRemote(string remoteOrderId);

        Task<IList<DigitalSignArchiveDTO>> GetOpen(Guid orderId);
    }
}
