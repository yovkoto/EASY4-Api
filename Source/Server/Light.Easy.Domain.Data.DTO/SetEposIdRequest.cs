namespace Light.Easy.Models.DTO.Booking
{
    using System;

    public class SetEposIdRequest
    {
        public Guid OrderId { get; set; }

        public string EposId { get; set; }
    }
}
