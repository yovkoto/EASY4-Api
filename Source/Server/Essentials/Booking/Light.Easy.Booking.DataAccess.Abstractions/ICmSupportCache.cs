namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Models.DTO.Booking;

    public interface ICmSupportCache
    {
        Task Process(ProcessDTO process);
    }
}