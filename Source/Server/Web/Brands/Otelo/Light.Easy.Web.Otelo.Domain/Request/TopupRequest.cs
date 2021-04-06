namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using System.Collections.Generic;
    using System.Net;

    public class TopupRequest : OteloBaseRequest
    {
        public TopupRequest(OperationContext context) : base(context)
        {
            CustomerLogin login = this.operation.model as CustomerLogin;
            this.url = $"/customers/{login.username}/topup/auto?channel={OteloBaseRequest.Channel}";
            this.method = System.Net.Http.HttpMethod.Get;
            this.authRequired = true;
        }
    }

    public class TopupUpdateRequest : TopupRequest
    {
        public TopupUpdateRequest(OperationContext context) : base(context)
        {
            this.method = System.Net.Http.HttpMethod.Put;
            this.successCodes = new List<int> { (int)HttpStatusCode.NoContent };
        }
    }

    public class TopupDeleteRequest : TopupRequest
    {
        public TopupDeleteRequest(OperationContext context) : base(context)
        {
            this.method = System.Net.Http.HttpMethod.Delete;
            this.successCodes = new List<int> { (int)HttpStatusCode.NoContent };
        }
    }

    public class TopupSingleRequest : OteloBaseRequest
    {
        public TopupSingleRequest(OperationContext context) : base(context)
        {
            CustomerLogin login = this.operation.model as CustomerLogin;
            this.url = $"/customers/{login.username}/topup/single?channel={OteloBaseRequest.Channel}";
            this.method = System.Net.Http.HttpMethod.Get;
            this.authRequired = true;
        }
    }

    public class TopupAutoRequest : OteloBaseRequest
    {
        public TopupAutoRequest(OperationContext context) : base(context)
        {
            CustomerLogin login = this.operation.model as CustomerLogin;
            this.url = $"/customers/{login.username}/topup/auto?channel={OteloBaseRequest.Channel}";
            this.method = System.Net.Http.HttpMethod.Get;
            this.authRequired = true;
        }
    }

    public class TopupSingleUpdateRequest : OteloBaseRequest
    {
        public TopupSingleUpdateRequest(OperationContext context) : base(context)
        {
            this.model = context.model as TopupSingle;
            this.method = System.Net.Http.HttpMethod.Post;
        }
    }
}
