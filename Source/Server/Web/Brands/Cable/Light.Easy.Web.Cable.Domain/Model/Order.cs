using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Light.Easy.Web.Cable.Domain.Model
{
    public class OrderBase
    {
        public Order order { get; set; }
    }

    public class Order 
    {
        public OrderCable cable { get; set; }

        public Agreements agreements { get; set; }
    }

    public class OrderCable
    {
        public Vendor vendorIdentification { get; set; }

        public PrivateOrder @private { get; set; }
    }

    public class PrivateOrder
    {
        public Customer customer { get; set; }

        public Selection selection { get; set; }
    }
}
