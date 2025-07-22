namespace Light.Easy.Gateway.Domain.Address.Messages
{
    using Light.Easy.Domain.Shared.Models;
    using System;
    using System.Collections.Generic;

    public class ValidateAddressesRequest : PersonOtelo
    {
        public Guid CorrelationId { get; set; }

        public List<Address> Addresses { get; set; }

        public EApiKeyType ApiKey { get; set; }
    }
}
