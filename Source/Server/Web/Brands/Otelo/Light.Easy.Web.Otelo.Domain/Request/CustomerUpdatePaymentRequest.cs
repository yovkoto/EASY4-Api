using Light.Easy.Domain.Security;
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
            Model.Customer.Payment data = this.operation.model as Model.Customer.Payment;
            this.retailerId = context.principal.VoId;
            this.method = HttpMethod.Put;
            this.model = data;
            this.url = $"/customers/data.contract.msisdn/tariffoptions?channel={OteloBaseRequest.Channel}&retailerId={this.retailerId}";
        }
    }
}
