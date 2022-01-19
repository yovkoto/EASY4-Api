namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public interface IOrdersRequest : ICableBaseMessage
    {
        public string Error { get; set; }

        OperationContextTyped<ProcessDTO> OperationContext { get; set; }

    }
}
