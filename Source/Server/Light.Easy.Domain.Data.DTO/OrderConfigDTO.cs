using Light.Easy.Domain.Common.Enums;
using Light.Easy.Domain.Shared.Models;

namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Models.DTO.Booking;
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

        public int? TypeId { get; set; }

        public string CustomerId { get; set; }

        public string Network { get; set; }

        public string Provider { get; set; }

        public bool? DifferentCustomer { get; set; }

        public bool? BusinessCustomer { get; set; }

        public int? SalutationId { get; set; }

        public CustomerDTO Customer { get; set; }

        public DateTime? PortingDate { get; set; }

        public DateTime? ContractEndDate { get; set; }

        public DateTime? CancellationDate { get; set; }
    }
}
