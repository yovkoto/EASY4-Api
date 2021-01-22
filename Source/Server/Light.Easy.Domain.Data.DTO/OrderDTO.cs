using Light.Easy.Domain.Shared.Enums;
using Light.Easy.Domain.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Models.DTO.Booking
{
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
    }
}
