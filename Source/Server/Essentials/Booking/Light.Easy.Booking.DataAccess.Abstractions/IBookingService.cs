using Light.Easy.Domain.Common.Interfaces;
using Light.Easy.Models.DTO.Booking;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Booking.DataAccess.Abstractions
{
    public interface IBookingService : IContainerService
    {
        ProcessDTO Auto(ProcessDTO process);
    }
}
