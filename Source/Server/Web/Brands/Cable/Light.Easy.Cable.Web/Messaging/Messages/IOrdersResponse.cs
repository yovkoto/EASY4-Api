namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using Light.Easy.Cable.Domain.Response;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public interface IOrdersResponse : ICableBaseMessage
    {
        OrderResponse OrdersIds { get; set; }
        string Error { get; set; }
    }
}
