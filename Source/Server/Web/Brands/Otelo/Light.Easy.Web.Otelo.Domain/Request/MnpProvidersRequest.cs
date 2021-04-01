using Light.Easy.Domain.Security;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Request
{
    public class MnpProvidersRequest : OteloBaseRequest
    {
        public MnpProvidersRequest(OperationContext context) : base(context)
        {
            this.url = $"/mnp-info/providers?market=PUC&channel={OteloBaseRequest.Channel}";
            this.method = HttpMethod.Get;
        }
    }
}
