using Light.Easy.Brand.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Request
{
    public class OteloBaseRequest : ApiRequest
    {
        public static string Channel => "POS";
    }
}
