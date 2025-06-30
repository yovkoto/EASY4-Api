namespace Light.Easy.Domain.Shared.Messaging.Messages
{
    using Light.Easy.Domain.Shared.Models;
    using System;

    public interface IValidateAddressResponse
    {
        public int Index { get; set; }

        public Guid CorrelationId { get; set; }

        public AddressResponse Address { get; set; }
    }
}
