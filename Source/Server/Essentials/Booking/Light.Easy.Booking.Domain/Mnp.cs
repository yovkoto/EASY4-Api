using Light.Easy.Domain.Common.Enums;
using Light.Easy.Domain.Data.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json.Serialization;

namespace Light.Easy.Booking.Domain
{
    [Table("Mnp", Schema = EntityBase.DefaultSchema)]
    public class Mnp : BaseEntity<int>
    {
        public Guid orderId { get; set; }

        public int typeId { get; set; }

        public bool differentCustomer { get; set; }

        public virtual Order order { get; set; }

        [NotMapped]
        [JsonIgnore]
        public EPortationType Type { get { return (EPortationType)this.typeId; } set { this.typeId = (int)value; } }
    }
}
