namespace Light.Easy.Domain.Data.DTO
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Light.Easy.Domain.Shared.Models;

    public class OrderBilling
    {
        public PersonAddress billingAddress { get; set; }

        public PersonAddress accountHolder { get; set; }

        public PaymentDTO payment { get; set; }
    }
}
