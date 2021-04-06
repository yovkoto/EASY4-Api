using Light.Easy.Domain.Security;
using Light.Easy.Web.Otelo.Domain.Model.Customer;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Request
{

    public class CustomerUpdatePhoneRequest : OteloBaseRequest
    {
        /// <summary>
        /// Will get or update the EmailValidation
        /// </summary>
        /// <param name="context"></param>
        /// <param name="update">If true an update will be exec uted</param>
        public CustomerUpdatePhoneRequest(OperationContext context) : base(context)
        {
            CustomerUpdatePhone data = this.operation.model as CustomerUpdatePhone;

            this.url = $"/customers/{context.clientContext.clientId}/address?channel={OteloBaseRequest.Channel}";
            this.method = System.Net.Http.HttpMethod.Put;
            this.model = data;
            this.authRequired = true;
        }
    }
}
