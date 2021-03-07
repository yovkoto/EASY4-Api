using Light.Easy.Brand.Abstractions;
using Light.Easy.Web.Otelo.Domain.Model.Consent;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Response
{
    public class ConsentsResponse : OteloBaseResponse, IApiResponse<Consents>
    {
        public new Consents data { get; set; }
    }
}
