namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using System.Collections.Generic;
    using Light.Easy.Cable.Domain.Model;

    public interface IServicesAddressResponse : ICableBaseMessage
    {
        List<Address> ServiceAddresses { get; set; }
    }
}
