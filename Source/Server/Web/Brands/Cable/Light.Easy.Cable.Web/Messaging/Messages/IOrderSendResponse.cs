namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using Light.Easy.Domain.Common.Models;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public interface IOrderSendResponse
    {
        public Guid CorrelationId { get; set; }
        public string Error { get; set; } // maybe OrderBase
    }
}
