namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Text.Json.Serialization;

    [Table("Customer", Schema = EntityBase.DefaultSchema)]
    public class Customer : BaseEntityPersonAddress<int>
    {
        public Guid ProcessId { get; set; }

        public string CustomerId { get; set; }

        public string EmailStatus { get; set; }

        public string Password { get; set; }

        public virtual Process Process { get; set; }

        public virtual Payment Payment { get; set; }

        public virtual ICollection<Contract> Contracts { get; set; }

        [NotMapped]
        [JsonIgnore]
        public ESalutation Salutation
        {
            get { return (ESalutation)this.SalutationId; }
            set { this.SalutationId = (int)value; }
        }
    }
}
