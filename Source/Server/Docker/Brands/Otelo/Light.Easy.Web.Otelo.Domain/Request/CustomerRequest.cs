using Light.Easy.Brand.Domain;
using Light.Easy.Domain.Web.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Request
{
    public class CustomerRequest : OteloBaseRequest
    {
        public CustomerRequest(OperationContext context) : base(context)
        {
            CustomerLogin login = this.operation.model as CustomerLogin;
            this.url = $"/customers/{login.username}";
            this.method = System.Net.Http.HttpMethod.Get;
            this.authRequired = true;
        }
    }
}
