namespace Light.Easy.Booking.Domain
{
    using System;

    public class SetDigitalSignArchiveDownloadedRequest
    {
        public Guid OrderId { get; set; }

        public DateTime Downloaded { get; set; }
    }
}
