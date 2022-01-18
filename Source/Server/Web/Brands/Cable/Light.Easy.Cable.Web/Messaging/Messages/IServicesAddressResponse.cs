namespace Light.Easy.Cable.Web.Messaging.Messages
{
    using Light.Easy.Cable.Domain.Model;
    using System.Collections.Generic;

    public interface IServicesAddressResponse : ICableBaseMessage
    {
        List<Address> ServiceAddresses { get; set; }
    }
}
