namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using Light.Easy.Cable.Domain.Response;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public interface IOrdersResponseMessage
    {
        string Error { get; set; }
        OrderResponse OrdersIds { get; set; }
    }
}
