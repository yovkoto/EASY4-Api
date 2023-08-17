namespace Light.Easy.Gateway.Domain.Address.Messages
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Shared.Models;

    public class ValidateAddressesRequest : PersonOtelo
    {
        public Guid CorrelationId { get; set; }

        public List<Address> Addresses { get; set; }

        public EApiKeyType ApiKey { get; set; }
    }
}
