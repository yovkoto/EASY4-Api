using Light.Easy.Domain.Security;
using Light.Easy.Web.Otelo.Domain.Model.Customer;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Request
{

    public class CustomerUpdatePaymentRequest : OteloBaseRequest
    {
        string retailerId;

        public CustomerUpdatePaymentRequest(OperationContext context) : base(context)
        {
            CustomerUpdatePayment data = this.operation.model as CustomerUpdatePayment;
            this.retailerId = context.principal.VoId;
            this.method = HttpMethod.Put;
            this.model = data;
            this.url = $"/customers/{context.clientContext.clientId}/tariffoptions?channel={OteloBaseRequest.Channel}&retailerId={this.retailerId}";
        }
    }
}
