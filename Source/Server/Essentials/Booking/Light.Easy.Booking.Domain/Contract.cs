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

        /// <summary>
        /// represents the booking.order which it belongs, is set after succssfull booking
        /// </summary>
        public Guid? orderId {get; set; }

        /// <summary>
        /// After otelo document.api we get an unique procvessid which is stored here
        /// </summary>
        public string remoteProcessId { get; set; }

        public string remoteCustomerId { get; set; }

        public DateTime? bookingDate { get; set; }

        public DateTime? created { get; set; }

        public DateTime? contractStartDate { get; set; }

        [NotMapped]
        public string model { get; set; }

        public virtual Customer customer { get; set; }

        public virtual Order order { get; set; }

        public virtual BookedProduct bookedProduct { get; set; }

        public virtual ICollection<BookableProduct> bookableProducts { get; set; }

        public virtual ContractCancellation contractCancellation { get; set; }
    }
}
