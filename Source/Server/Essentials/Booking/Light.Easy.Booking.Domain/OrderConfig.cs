namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;

    public class OrderConfig : BaseEntityCreatedChanged<int>
    {
        public OrderConfig() : base() { }

        public Guid OrderId { get; set; }

        public string Msisdn { get; set; }

        public string Imei { get; set; }

        public string Sim { get; set; }

        public string Code { get; set; }

        public virtual Order Order { get; set; }
    }
}
