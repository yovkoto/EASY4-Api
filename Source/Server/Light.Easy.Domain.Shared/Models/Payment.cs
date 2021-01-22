using Light.Easy.Domain.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Shared.Models
{
    public class Payment
    {
        public EPaymentType paymentType { get; set; }

        public string iban { get; set; }

        public string owner { get; set; }
    }
}
