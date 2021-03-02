using Light.Easy.Brand.Domain;
using Light.Easy.Web.Cable.Domain.Request;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Light.Easy.Web.Cable.Domain.Request
{
    public class PortfolioRequest : CableBaseRequest
    {
        public PortfolioRequest() {
            this.url = $"/portfolio";
        }
    }
}
