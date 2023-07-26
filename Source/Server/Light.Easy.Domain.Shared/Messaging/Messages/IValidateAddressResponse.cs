namespace Light.Easy.Domain.Shared.Messaging.Messages
{
    using System;
    using Light.Easy.Domain.Shared.Models;

    public interface IValidateAddressResponse
    {
        public int Index { get; set; }

        public Guid CorrelationId { get; set; }

        public AddressResponse Address { get; set; }
    }
}
