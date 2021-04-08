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
        public Guid processId { get; set; }

        public string customerId { get; set; }

        public string emailStatus { get; set; }

        public string password { get; set; }

        public virtual Process process { get; set; }

        public virtual Payment payment { get; set; }

        public virtual ICollection<Contract> contracts { get; set; }

        [NotMapped]
        [JsonIgnore]
        public ESalutation Salutation
        {
            get { return (ESalutation)this.salutationId; }
            set { this.salutationId = (int)value; }
        }
    }
}
