using Light.Easy.Domain.Data.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Light.Easy.Booking.Domain
{
    [Table("Hardware", Schema = EntityBase.DefaultSchema)]
    public class Hardware : BaseEntity<int>
    {
        public string hardwareId { get; set; }

        public int productId { get; set; }

        public virtual BookableProduct product { get; set; }
    }
}
