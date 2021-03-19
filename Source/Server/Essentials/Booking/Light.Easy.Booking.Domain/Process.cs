using Light.Easy.Domain.Data.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Light.Easy.Booking.Domain
{
    [Table("Process", Schema = EntityBase.DefaultSchema)]
    public class Process : BaseEntityCreatedChanged<Guid>
    {
        public Process() : base() { }

        public virtual ICollection<Order> orders { get; set; }

        public Guid operationId { get; set; }

        public string creator { get; set; }

        public virtual Customer customer { get; set; }
    }
}
