namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Contract", Schema = EntityBase.DefaultSchema)]
    public class Contract : BaseEntity<int>
    {
        public string ContractId { get; set; }

        public string Msisdn { get; set; }

        /// <summary>
        /// represents the booking.order which it belongs, is set after succssfull booking
        /// </summary>
        public Guid? OrderId {get; set; }

        /// <summary>
        /// After otelo document.api we get an unique procvessid which is stored here
        /// </summary>
        public string RemoteProcessId { get; set; }

        public string RemoteCustomerId { get; set; }

        public DateTime? BookingDate { get; set; }

        public DateTime? Created { get; set; }

        public DateTime? ContractStartDate { get; set; }

        [NotMapped]
        public string model { get; set; }

        public virtual Customer Customer { get; set; }

        public virtual Order Order { get; set; }

        public virtual BookedProduct BookedProduct { get; set; }

        public virtual ICollection<BookableProduct> BookableProducts { get; set; }

        public virtual ContractCancellation ContractCancellation { get; set; }
    }
}
