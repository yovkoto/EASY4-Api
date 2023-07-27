namespace Light.Easy.Gateway.Domain.Address.Messages
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Shared.Models;

    public class ValidateAddressesResponse
    {
        public List<AddressResponse> Addresses { get; set; }
    }
}
