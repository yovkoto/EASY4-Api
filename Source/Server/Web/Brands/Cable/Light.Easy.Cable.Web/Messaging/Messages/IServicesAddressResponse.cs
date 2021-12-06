namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using Light.Easy.Cable.Domain.Model;
    using System;
    using System.Collections.Generic;

    public interface IServicesAddressResponse
    {
        Guid CorrelationId { get; set; }

        List<Address> ServiceAddresses { get; set; }
    }
}
