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

        public virtual ICollection<Order> Orders { get; set; }

        public Guid OperationId { get; set; }

        public int BusinessCase { get; set; }

        public string Creator { get; set; }

        public virtual Customer Customer { get; set; }
    }
}
