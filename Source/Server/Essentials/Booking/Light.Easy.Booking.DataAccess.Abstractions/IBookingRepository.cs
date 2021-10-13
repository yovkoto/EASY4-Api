namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using System;
    using System.Threading.Tasks;

    public interface IBookingRepository : IReadWriteRepository<Process, Guid>
    {
        Task UpdateProcessAsync(Process entity);
    }
}
