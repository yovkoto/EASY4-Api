namespace Light.Easy.Domain.Data.DTO
{
    using System;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;

    public class MnpDTO : Mnp
    {
        public Guid Id { get; set; }

        public CustomerDTO Customer { get; set; }

        public string Network { get; set; }

        public string Provider { get; set; }

        /// <summary>
        /// represents the customerid at previous provider
        /// </summary>
        public string CustomerNumber { get; set; }

        public string PortingNumber { get; set; }

        public bool PortingConsent { get; set; }

        public EPortingDateType PortingType { get; set; }

        public EPortingNumberAmount PortingAmount { get; set; }

        public DateTime? PortingDate { get; set; }

        public bool Consent { get; set; }

        public Guid OrderId { get; set; }

        /// <summary>
        /// only for kabel dsl
        /// </summary>
        public OrderDelivery AccessOwner { get; set; }
    }
}
