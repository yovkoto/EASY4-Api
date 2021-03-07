namespace Light.Easy.Models.DTO.Booking
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Models;
    using System;

    public class OrderDTO
    {
        public Guid id { get; set; }

        public Guid availabilityId { get; set; }

        public Tree selection { get; set; }

        public string catKey { get; set; }

        public string brandKey { get; set; }

        public string msisdn { get; set; }

        public string imei { get; set; }

        public string activationCode { get; set; }

        public ECreditDebit creditDebitType { get; set; }

        public DateTime activationDate { get; set; }

        public DateTime portationDate { get; set; }

        public EPortationType portationType { get; set; }

        public EActionAddressType deliveryType { get; set; }

        public EActionAddressType instType { get; set; }

        public CustomerDTO customer { get; set; }

        /// <summary>
        /// Mnp moved from customer to Order since one customer cann book more the one MNP at the same time
        /// </summary>
        public Mnp mnp { get; set; }

        /// <summary>
        /// Object will be used to deliver data models which come from E3
        /// </summary>
        public object supportData { get; set; }
    }
}
