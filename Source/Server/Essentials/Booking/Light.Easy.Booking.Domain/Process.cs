namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;
    using System.Reflection;

    public class Process : BaseEntityCreatedChanged<Guid>
    {
        public Process()
            : base() { }

        public virtual ICollection<Order> Orders { get; set; }

        public Guid OperationId { get; set; }

        /// <summary>
        /// Gets the id of the parent process.
        /// </summary>
        public Guid? ParentId { get; set; }

        public int BusinessCase { get; set; }

        public string Creator { get; set; }

        public int? CustomerId { get; set; }

        public virtual Customer Customer { get; set; }
    }
}
