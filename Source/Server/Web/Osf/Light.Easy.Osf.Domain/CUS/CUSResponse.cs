namespace Light.Easy.Osf.Domain.CUS
{
    using Light.Easy.Brand.Domain;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.Domain.Common;
    using System.Collections.Generic;

    public class CUSResponse : OsfErrorRequestModel
    {
        public Customer Customer { get; set; }

        public PaymentDTO Payment { get; set; }

        public Address Address { get; set; }

        public List<Contract> Contracts { get; set; }
    }

    public class Contract
    {
        public string Brand { get; set; }

        public string ContractId { get; set; }

        public string CustomerId { get; set; }

        public string Product { get; set; }

        public Msisdn Msisdn { get; set; }
    }

    public class Msisdn
    {
        public string Ndc { get; set; }

        public string Cc { get; set; }
    }
}
