namespace Light.Easy.Web.Cable.Domain.Model
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using System.Collections.Generic;

    public class Address : Easy.Domain.Shared.Models.Address
    {
        public string addressId { get; set; }

        public string region { get; set; }
    }

    public class ServiceAddresses : BaseModelContext<string>, IContainsError
    {
        public List<Address> serviceAddresses { get; set; }
    }
}
