using Light.Easy.Domain.Data.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Light.Easy.Booking.Domain
{
    [Table("Customer", Schema = EntityBase.DefaultSchema)]
    public class Customer : BaseEntity<int>
    {
        public string firstname { get; set; }
        
        public Guid processId { get; set; }

        public virtual Process process { get; set; }
    }
}
