using Light.Easy.Domain.Common.Enums;
using Light.Easy.Domain.Data.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json.Serialization;

namespace Light.Easy.Booking.Domain
{
    [Table("Payment", Schema = EntityBase.DefaultSchema)]
    public class Payment : BaseEntity<int>
    {
        public int typeId { get; set; }

        public string iban { get; set; }

        public string owner { get; set; }

        public int customerId { get; set; }

        public virtual Customer customer { get; set; }

        [NotMapped]
        [JsonIgnore]
        public EPaymentType Type {
            get { return (EPaymentType)this.typeId; }
            set { this.typeId = (int)value; }
        }
    }
}
