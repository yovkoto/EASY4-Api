namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

    public class Customer : BaseEntityPersonAddress<int>
    {
        public Guid ProcessId { get; set; }

        public string CustomerId { get; set; }

        public string Email { get; set; }

        public string EmailStatus { get; set; }

        public string Password { get; set; }

        public string Tel { get; set; }

        public virtual Payment Payment { get; set; }

        public virtual Evn Evn { get; set; }

        public virtual Consent Consent { get; set; }

        public virtual Identification Identification { get; set; }

        public virtual ICollection<Contract> Contracts { get; set; }

        [JsonIgnore]
        public ESalutation Salutation
        {
            get { return (ESalutation)this.SalutationId; }
            set { this.SalutationId = (int)value; }
        }
    }
}
