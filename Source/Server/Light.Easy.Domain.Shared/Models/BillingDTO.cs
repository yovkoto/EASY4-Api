namespace Light.Easy.Domain.Shared.Models
{
    using System;

    public class OrderBilling
    {
        public PersonAddress billingAddress { get; set; }

        public PersonAddress accountHolder { get; set; }

        public Payment payment { get; set; }
    }
}
