using Light.Easy.Domain.Common.Enums;
using Light.Easy.Domain.Shared.Models;

namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Models.DTO.Booking;
    using Newtonsoft.Json;
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    public class OrderConfigDTO : BaseEntity<Guid>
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

        public bool? DifferentCustomer { get; set; }

        public bool? BusinessCustomer { get; set; }

        public string PortingNumber { get; set; }

        public DateTime? PortingDate { get; set; }

        public DateTime? ContractEndDate { get; set; }

        public DateTime? CancellationDate { get; set; }

        [NotMapped]
        public ERequiredHomeNumber RequiredCallNumberOnOrOff { get; set; }

        /// <summary>
        /// only for kabel dsl
        /// </summary>
        [NotMapped]
        public OrderDelivery AccessOwner { get; set; }

        [NotMapped]
        public Person Customer { get; set; }

        [NotMapped]
        public Tel TequiredCallNumber { get; set; }
    }
}
