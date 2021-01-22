using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Shared.Models
{
    public class OrderDelivery 
    {
        public Address address { get; set; }

        public Person person { get; set; }

        public Tel tel { get; set; }

        public DateTime? deliveryDate { get; set; }

        public string callbackTime { get; set; }
    }
}
