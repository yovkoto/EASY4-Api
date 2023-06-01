using Light.Easy.Domain.Common.Enums;
using Light.Easy.Domain.Shared.Models;

namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Models.DTO.Booking;
    using Newtonsoft.Json;
    using System;

    public class OrderConfigDTO : BaseEntity<Guid>
    {
        public string Msisdn { get; set; }

        public string Imei { get; set; }

        public string ActivationCode { get; set; }

        public ERequiredHomeNumber RequiredCallNumberOnOrOff { get; set; }

        public Tel TequiredCallNumber { get; set; }

        public Guid OrderId { get; set; }

        public string Sim { get; set; }

        /// <summary>
        /// configuration type 
        /// </summary>
        public int? TypeId { get; set; }

        /// <summary>
        /// asap, contractEnd etc
        /// </summary>
        public int? PortingTypeId { get; set; }

        /// <summary>
        /// used for cabel - single, multiple, later 
        /// </summary>
        public int? PortingNumberTypeId { get; set; }

        public string CustomerId { get; set; }

        public string Network { get; set; }

        public string Provider { get; set; }

        public bool? PortingConsent { get; set; }

        public bool? DifferentCustomer { get; set; }

        public bool? BusinessCustomer { get; set; }

        public string PortingNumber { get; set; }

        public string Firstname { get; set; }

        public string Surname { get; set; }

        public DateTime? Birthday { get; set; }

        public int? SalutationId { get; set; }

        public CustomerDTO Customer { get; set; }

        public DateTime? PortingDate { get; set; }

        public DateTime? ContractEndDate { get; set; }

        public DateTime? CancellationDate { get; set; }

        /// <summary>
        /// only for kabel dsl
        /// </summary>
        public OrderDelivery AccessOwner { get; set; }

        [JsonIgnore]
        public EPortationType PortingType { get { return (EPortationType)this.PortingTypeId; } set { this.PortingTypeId = (int)value; } }

        [JsonIgnore]
        public EPortingNumberType PortingNumberType { get { return (EPortingNumberType)this.PortingTypeId; } set { this.PortingTypeId = (int)value; } }
    }
}
