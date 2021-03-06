using Light.Easy.Brand.Abstractions;
using Light.Easy.Web.Cable.Domain.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Cable.Domain.Response
{
    public class AddressResponse : CableBaseResponse, IApiResponse<ServiceAddresses>
    {
        //public List<Address> data { get; set; }
        public new ServiceAddresses data { get; set; }
    }
}
