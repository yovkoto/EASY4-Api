namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Models.DTO.Booking;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface ICmSupportCache
    {
        Task Process(ProcessDTO process);
    }
}