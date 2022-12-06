namespace Light.Easy.Gateway.Domain.Address.Messages
{
    using Light.Easy.Domain.Shared.Models;
    using System.Collections.Generic;

    public class ValidateAddressesResponse
    {
        public List<AddressResponse> Addresses { get; set; }
    }
}
