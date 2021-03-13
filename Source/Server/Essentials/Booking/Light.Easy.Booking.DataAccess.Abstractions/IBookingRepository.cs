using Light.Easy.Booking.Domain;
using Light.Easy.Domain.DataAccess.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Booking.DataAccess.Abstractions
{
    public interface IBookingRepository : IReadWriteRepository<Process, Guid>
    {

    }
}
