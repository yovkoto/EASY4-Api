namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using System;

    public interface IBookingRepository : IReadWriteRepository<Process, Guid>
    {

    }
}
