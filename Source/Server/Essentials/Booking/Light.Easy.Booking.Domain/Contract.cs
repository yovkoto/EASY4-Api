namespace Light.Easy.Booking.Domain
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Shared.Attributes;

    public class Contract : BaseEntity<int>
    {
        public string ContractId { get; set; }

        public string Msisdn { get; set; }

        /// <summary>
        /// represents the booking.order which it belongs, is set after succssfull booking.
        /// </summary>
        public Guid? OrderId { get; set; }

        /// <summary>
        /// After otelo document.api we get an unique procvessid which is stored here.
        /// </summary>
        public string RemoteProcessId { get; set; }

        public string RemoteCustomerId { get; set; }

        public DateTime? BookingDate { get; set; }

        public DateTime? Created { get; set; }

        public DateTime? ContractStartDate { get; set; }

        public string Model { get; set; }

        public int? CustomerId { get; set; }

        public virtual Customer Customer { get; set; }

        [Parent]
        public virtual Order Order { get; set; }

        public virtual BookedProduct BookedProduct { get; set; }

        public virtual ICollection<BookableProduct> BookableProducts { get; set; }

        public virtual ContractCancellation ContractCancellation { get; set; }

        /// <summary>
        /// will hold information for Tivano unique contractId(different from usual ContractId column) that is later used in step activate
        /// v.g. ->  tivano contract is activated in 1 step, after okay we receive this prop that we use to fetch the PDF with
        /// the usual ContractId (ARC*****) structure has nothing to do with this property
        /// </summary>
        public string ExternalId { get; set; }
    }
}
