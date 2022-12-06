namespace Light.Easy.Gateway.Api.Messaging.Messages
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Models;
    using System;
    using System.Collections.Generic;

    public interface IValidateAddressesRequest
    {
        public Guid CorrelationId { get; set; }
        public List<Address> Addresses { get; set; }
        public EApiKeyType ApiKey { get; set; }
    }
}
