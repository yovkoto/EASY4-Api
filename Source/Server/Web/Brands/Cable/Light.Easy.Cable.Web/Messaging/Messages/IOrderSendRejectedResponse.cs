namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;


    public interface IOrderSendRejectedResponse
    {
        public Guid CorrelationId { get; set; }
        public string Error { get; set; } // maybe OrderBase
    }
    public class OrderSendRejectedResponse : IOrderSendRejectedResponse
    {
        public Guid CorrelationId { get; set; }
        public string Error { get; set; } // maybe OrderBase
    }
}
