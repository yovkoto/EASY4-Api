namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Shared.Models;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class OrderBillingDTO
    {
        public PersonAddress BillingAddress { get; set; }

        public PersonAddress AccountHolder { get; set; }

        public PaymentDTO Payment { get; set; }
    }
}
