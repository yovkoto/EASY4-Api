namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Models.DTO.Booking;

    /// <summary>
    /// intrface to describe all booking processes
    /// </summary>
    public interface IBookingService : IContainerService
    {
        ProcessDTO Auto(ProcessDTO process);

        OrderDTO AddDocumentToOrder(IAddDocumentToOrder document);
    }
}
