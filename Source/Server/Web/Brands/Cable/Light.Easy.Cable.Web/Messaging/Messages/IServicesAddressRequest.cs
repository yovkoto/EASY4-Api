namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Domain.Security;
    using System;

    public interface IServicesAddressRequest
    {
        Guid CorrelationId { get; set; }

        OperationContextTyped<Easy.Domain.Shared.Models.Address> OperationContext { get; set; }
    }
}
