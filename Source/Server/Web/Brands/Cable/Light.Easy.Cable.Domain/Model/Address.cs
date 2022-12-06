namespace Light.Easy.Cable.Domain.Model
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class Address : Easy.Domain.Shared.Models.Address
    {
        public string addressId { get; set; }

        public string region { get; set; }

        //[JsonProperty("house_number")]
        public new string HouseNumber { get; set; }
    }

    public class ServiceAddresses : BaseModelContext<string>, IContainsError
    {
        public List<Address> serviceAddresses { get; set; }
    }
}
