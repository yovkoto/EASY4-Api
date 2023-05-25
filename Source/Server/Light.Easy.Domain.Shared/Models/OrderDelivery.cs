namespace Light.Easy.Domain.Shared.Models
{
    using System;

    public class OrderDelivery
    {
        public Address Address { get; set; }

        public Person Person { get; set; }

        public Tel Tel { get; set; }

        public DateTime? DeliveryDate { get; set; }

        public string CallbackTime { get; set; }
    }
}
