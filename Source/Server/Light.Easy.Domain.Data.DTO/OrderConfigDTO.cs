namespace Light.Easy.Domain.Data.DTO
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;
    using Newtonsoft.Json;

    public class OrderConfigDTO : BaseEntity<int>
    {
        public string Msisdn { get; set; }

        public string Imei { get; set; }

        public string ActivationCode { get; set; }

        public string Sim { get; set; }

        public Guid OrderId { get; set; }

        /// <summary>
        /// configuration type
        /// </summary>
        public int? TypeId { get; set; }

        public string CustomerId { get; set; }

        public string Network { get; set; }

        public string Provider { get; set; }

        public bool? PortingConsent { get; set; }

        public bool? BusinessCustomer { get; set; }

        public string PortingNumber { get; set; }

        public DateTime? PortingDate { get; set; }

        public DateTime? ContractEndDate { get; set; }

        public DateTime? CancellationDate { get; set; }

        [NotMapped]
        public ERequiredHomeNumber RequiredCallNumberOnOrOff { get; set; }

        [NotMapped]
        public Tel RequiredCallNumber { get; set; }
    }
}
