using Light.Easy.Domain.Shared.Models;
using System.Collections.Generic;

namespace Light.Easy.Gateway.Api.Messaging.Messages
{
    public interface IValidateAddressesResponse
    {
        public List<AddressResponse> Addresses { get; set; }
    }
}
