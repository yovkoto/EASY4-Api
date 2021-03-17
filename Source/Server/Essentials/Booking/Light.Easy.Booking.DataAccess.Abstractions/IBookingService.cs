using Light.Easy.Domain.Common.Interfaces;
using Light.Easy.Domain.Messaging.Abstractions;
using Light.Easy.Domain.Shared.Models;
using Light.Easy.Models.DTO.Booking;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Booking.DataAccess.Abstractions
{
    /// <summary>
    /// intrface to describe all booking processes
    /// </summary>
    public interface IBookingService : IContainerService
    {
        ProcessDTO Auto(ProcessDTO process);

        OrderDTO AddDocumentToOrder(IAddDocumentToOrder document);
    }
}
