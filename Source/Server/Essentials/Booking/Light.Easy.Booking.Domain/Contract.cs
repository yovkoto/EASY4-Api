namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Contract", Schema = EntityBase.DefaultSchema)]
    public class Contract : BaseEntity<int>
    {
        public string contractId { get; set; }

        public string msisdn { get; set; }

        public DateTime? created { get; set; }

        public DateTime? contractStartDate { get; set; }

        [NotMapped]
        public string model { get; set; }

        public virtual Customer customer { get; set; }

        public virtual BookedProduct bookedProduct { get; set; }

        public virtual ICollection<BookableProduct> bookableProducts { get; set; }

        public virtual ContractCancellation contractCancellation { get; set; }
    }
}
