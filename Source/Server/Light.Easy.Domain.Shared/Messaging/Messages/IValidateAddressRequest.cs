namespace Light.Easy.Domain.Shared.Messaging.Messages
{
    using Light.Easy.Domain.Shared.Models;
    using System;

    public class IValidateAddressRequest
    {
        public int Index { get; set; }
        public Guid CorrelationId { get; set; }
        public Address Address { get; set; }
    }
}
