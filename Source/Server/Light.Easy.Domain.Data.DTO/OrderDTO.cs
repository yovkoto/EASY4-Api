namespace Light.Easy.Models.DTO.Booking
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Models;
    using System;

    public class OrderDTO
    {
        public Guid Id { get; set; }

        public Guid AvailabilityId { get; set; }

        public Tree Selection { get; set; }

        public string CatKey { get; set; }

        public string BrandKey { get; set; }

        public string Msisdn { get; set; }

        public string Imei { get; set; }

        public string ActivationCode { get; set; }

        public ECreditDebit CreditDebitType { get; set; }

        public DateTime ActivationDate { get; set; }

        public DateTime PortationDate { get; set; }

        public EPortationType PortationType { get; set; }

        public EActionAddressType DeliveryType { get; set; }

        public EActionAddressType InstType { get; set; }
    }
}
