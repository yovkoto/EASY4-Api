using Light.Easy.Domain.Shared.Models;
using System.Collections.Generic;

namespace Light.Easy.Web.Gateway.Messaging.Messages
{
    public interface IValidateAddressesResponse
    {
        public List<AddressResponse> Addresses { get; set; }
    }
}
