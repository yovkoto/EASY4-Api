using Light.Easy.Brand.Domain;
using Light.Easy.Domain.Web.Context;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Request
{
    public class OteloBaseRequest : ApiRequest
    {
        public static string Channel => "POS";

        public OteloBaseRequest() { }

        public OteloBaseRequest(OperationContext context) : base(context) { }
    }
}
