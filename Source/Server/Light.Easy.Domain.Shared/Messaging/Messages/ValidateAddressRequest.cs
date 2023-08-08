namespace Light.Easy.Domain.Shared.Messaging.Messages
{
    using System;
    using Light.Easy.Domain.Shared.Models;

    public class ValidateAddressRequest : PersonOtelo
    {
        public int Index { get; set; }

        public Guid CorrelationId { get; set; }

        public Address Address { get; set; }
    }
}
