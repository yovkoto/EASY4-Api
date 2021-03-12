using Light.Easy.Domain.Data.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Light.Easy.Booking.Domain
{
    [Table("Mnp", Schema = EntityBase.DefaultSchema)]
    public class Mnp : BaseEntity<int>
    {
        public Guid orderId { get; set; }

        public virtual Order order { get; set; }
    }
}
