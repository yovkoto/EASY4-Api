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

        public virtual Order Order { get; set; }
    }
}
