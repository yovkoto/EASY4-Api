namespace Light.Easy.Cable.Domain.Model
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Services.Mapping;
    using Newtonsoft.Json;

    public class Address : Easy.Domain.Shared.Models.Address
    {
        public string Region { get; set; }

        // [JsonProperty("house_number")]

        /// <summary>
        /// Overrides the base.Housenumber for cable, because the default HouseNumber serializes to json like house_number
        /// </summary>
        public new string HouseNumber { get; set; }

        public Address GetAddressForApi()
        {
            return new Address()
            {
                Zipcode = this.Zip,
                City = this.City,
                Street = this.Street,
                HouseNumber = this.Nr,
                HouseNumberExtra = string.IsNullOrEmpty(this.Nre) ? null : this.Nre,
                District = string.IsNullOrEmpty(this.District) ? Defaults.NA : this.District
            };
        }

        public static Address FromBase(Easy.Domain.Shared.Models.Address data)
        {
            var addr = MappingProfile.MapperInstance.Map<Easy.Domain.Shared.Models.Address, Address>(data);

            return addr.GetAddressForApi();
        }
    }

    public class ServiceAddresses : BaseModelContext<string>, IContainsError
    {
        [JsonProperty("serviceAddresses")]
        public List<Address> Items { get; set; }
    }
}
