namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Process", Schema = EntityBase.DefaultSchema)]
    public class Process : BaseEntityCreatedChanged<Guid>
    {
        public Process() : base() { }

        public virtual ICollection<Order> orders { get; set; }

        public Guid operationId { get; set; }

        public int businessCase { get; set; }

        public string creator { get; set; }

        public virtual Customer customer { get; set; }
    }
}
