using Light.Easy.Brand.Abstractions;
using Light.Easy.Web.Otelo.Domain.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Response
{
    public class MnpProvidersResponse : OteloBaseResponse, IApiResponse<MnpProviders>
    {
        public new MnpProviders data { get; set; }
    }
}
