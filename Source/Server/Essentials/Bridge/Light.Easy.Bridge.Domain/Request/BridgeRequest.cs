namespace Light.Easy.Bridge.Domain.Request
{
    using Light.Easy.Bridge.Domain.Model;
    using Light.Easy.Domain.Security;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Text;
    using static Light.Easy.Bridge.Domain.Request.BridgeBaseRequst;

    public class BridgeRequest : BridgeBaseRequest
    {
        public BridgeRequest(OperationContext context)
        {

            this.Model = context.Model;
            this.Operation = context;
            this.Method = HttpMethod.Post;
            this.Url = $"/bridge/com/send";
        }
    }
}
