using Light.Easy.Domain.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Request
{
    public class BelatedPortingRequest : OteloBaseRequest
    {
        public BelatedPortingRequest(OperationContext operation) : base(operation)
        {
            this.url = $"/product-order/initiate?channel={OteloBaseRequest.Channel}";// &retailerId={operation.principal.VoId}";
            this.method = System.Net.Http.HttpMethod.Post;
        }
    }
}
