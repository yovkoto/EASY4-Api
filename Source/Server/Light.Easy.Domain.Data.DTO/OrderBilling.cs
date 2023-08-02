namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Shared.Models;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class OrderBilling
    {
        public PersonAddress billingAddress { get; set; }

        public PersonAddress accountHolder { get; set; }

        public PaymentDTO payment { get; set; }
    }
}
