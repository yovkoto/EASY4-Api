namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;

    public class Process : BaseEntityCreatedChanged<Guid>
    {
        public Process()
            : base()
        {
        }

        public virtual ICollection<Order> Orders { get; set; }

        public Guid OperationId { get; set; }

        /// <summary>
        /// Gets the id of the parent process.
        /// </summary>
        public Guid? ParentId { get; set; }

        public int BusinessCase { get; set; }

        public string Creator { get; set; }

        public int? CustomerId { get; set; }

        public string CsInitiateId { get; set; }

        public string CsConfirmId { get; set; }

        public virtual Customer Customer { get; set; }
    }
}
