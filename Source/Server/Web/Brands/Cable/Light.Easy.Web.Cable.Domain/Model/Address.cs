using Light.Easy.Domain.Common.Interfaces;
using Light.Easy.Domain.Data.DTO.Base;
using System.Collections.Generic;

namespace Light.Easy.Web.Cable.Domain.Model
{
    public class Address : Easy.Domain.Shared.Models.Address
    {
        public string addressId { get; set; }

        public string region { get; set; }
    }

    public class ServiceAddresses : BaseModel<string>, IContainsError
    { 
        public List<Address> serviceAddresses { get; set; }
    }
}
