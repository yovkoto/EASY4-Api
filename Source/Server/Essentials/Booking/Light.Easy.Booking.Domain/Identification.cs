namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Shared.Attributes;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class Identification : BaseEntity<int>
    {
        public string Number { get; set; }

        public string Authority { get; set; }

        public string Medium { get; set; }

        public string Nationality { get; set; }

        public DateTime? ValidTo { get; set; }

        public DateTime? ValidFrom { get; set; }

        public string IdentPerson { get; set; }

        public int CustomerId { get; set; }

        [Parent]
        public virtual Customer Customer { get; set; }
    }
}
