using Light.Easy.Domain.Data.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Light.Easy.Booking.Domain
{
    [Table("OrderProduct", Schema = BookingEntityBase.DefaultSchema)]
    public class Product : BaseEntity<int>
    {
        public string productId { get; set; }

        public string hardwareId { get; set; }

        public string catId { get; set; }

        public int orderId { get; set; }

        public virtual Order order { get; set; }

        public virtual ICollection<Option> options { get; set; }
    }

    [Table("Option", Schema = BookingEntityBase.DefaultSchema)]
    public class Option : BaseEntity<int>
    {
        public string optionId { get; set; }

        public int productId { get; set; }

        public virtual Product product { get; set; }
    }
}
