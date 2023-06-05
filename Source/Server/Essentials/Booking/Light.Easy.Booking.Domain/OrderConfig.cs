namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Data.DTO;
    using System;
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

    public class OrderConfig : OrderConfigDTO
    {
        public OrderConfig() : base() { }

        public string Firstname { get; set; }

        public string Surname { get; set; }

        public DateTime? Birthday { get; set; }

        public int? SalutationId { get; set; }

        public virtual Order Order { get; set; }
    }
}
