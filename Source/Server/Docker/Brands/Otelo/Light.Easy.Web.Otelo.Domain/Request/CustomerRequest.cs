using Light.Easy.Brand.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Request
{
    public class CustomerRequest : OteloBaseRequest
    {
        public CustomerRequest(CustomerLogin login)
        {
            this.url = $"/customers/{login.username}";
            this.method = System.Net.Http.HttpMethod.Get;
            this.authRequired = true;
        }
    }
}
