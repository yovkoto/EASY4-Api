using Light.Easy.Domain.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Request
{
    public class ConsentsRequest : OteloBaseRequest
    {
        public ConsentsRequest(OperationContext operation) : base(operation)
        {
            this.url = $"/consents/initiate?channel={OteloBaseRequest.Channel}";// &retailerId={operation.principal.VoId}";
            this.method = System.Net.Http.HttpMethod.Post;
        }
    }
}
