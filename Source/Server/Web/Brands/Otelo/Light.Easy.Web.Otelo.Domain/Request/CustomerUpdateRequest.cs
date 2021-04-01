using Light.Easy.Domain.Security;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Request
{

    public class CustomerUpdateRequest : OteloBaseRequest
    {
        string retailerId;

        public CustomerUpdateRequest(OperationContext context) : base(context)
        {
            Model.Customer.Customer data = this.operation.model as Model.Customer.Customer;
            this.retailerId = context.principal.VoId;
            this.method = HttpMethod.Put;
            this.model = data;
            this.url = $"/customers/{data.contract.msisdn}/tariffoptions?channel={OteloBaseRequest.Channel}&retailerId={this.retailerId}";
        }
    }
}
