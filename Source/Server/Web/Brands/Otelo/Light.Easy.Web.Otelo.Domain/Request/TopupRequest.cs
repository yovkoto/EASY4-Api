namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using System.Collections.Generic;
    using System.Net;

    public class TopupRequest : OteloBaseRequest
    {
        public TopupRequest(OperationContext context)
            : base(context)
        {
            CustomerLogin login = this.Operation.Model as CustomerLogin;
            this.Url = $"/customers/{login.Username}/topup/auto?channel={OteloBaseRequest.Channel}";
            this.Method = System.Net.Http.HttpMethod.Get;
            this.AuthRequired = true;
        }
    }

    public class TopupUpdateRequest : TopupRequest
    {
        public TopupUpdateRequest(OperationContext context)
            : base(context)
        {
            this.Method = System.Net.Http.HttpMethod.Put;
            this.SuccessCodes = new List<int> { (int)HttpStatusCode.NoContent };
        }
    }

    public class TopupDeleteRequest : TopupRequest
    {
        public TopupDeleteRequest(OperationContext context)
            : base(context)
        {
            this.Method = System.Net.Http.HttpMethod.Delete;
            this.SuccessCodes = new List<int> { (int)HttpStatusCode.NoContent };
        }
    }

    public class CustomerTopupSingleRequest : OteloBaseRequest
    {
        public CustomerTopupSingleRequest(OperationContext context)
            : base(context)
        {
            CustomerLogin login = this.Operation.Model as CustomerLogin;
            this.Url = $"/customers/{login.Username}/topup/single?channel={OteloBaseRequest.Channel}";
            this.Method = System.Net.Http.HttpMethod.Get;
            this.AuthRequired = true;
        }
    }

    public class BrandTopupSingleRequest : OteloBaseRequest
    {
        public BrandTopupSingleRequest(OperationContext context)
            : base(context)
        {
            this.Url = $"/topup?channel={OteloBaseRequest.Channel}&market=PUA";
            this.Method = System.Net.Http.HttpMethod.Get;
        }
    }

    public class TopupAutoRequest : OteloBaseRequest
    {
        public TopupAutoRequest(OperationContext context)
            : base(context)
        {
            CustomerLogin login = this.Operation.Model as CustomerLogin;
            this.Url = $"/customers/{login.Username}/topup/auto?channel={OteloBaseRequest.Channel}";
            this.Method = System.Net.Http.HttpMethod.Get;
            this.AuthRequired = true;
        }
    }

    public class TopupAutoUpdateRequest : OteloBaseRequest
    {
        public TopupAutoUpdateRequest(OperationContext context)
            : base(context)
        {
            var model = context.Model as TopupAutoUpdate;
            this.Model = model;
            this.Url = $"/customers/{context.ClientContext.ClientId}/topup/auto?channel={OteloBaseRequest.Channel}";
            this.Method = System.Net.Http.HttpMethod.Put;
            this.AuthRequired = true;
        }
    }

    public class TopupAutoDeleteRequest : OteloBaseRequest
    {
        public TopupAutoDeleteRequest(OperationContext context)
            : base(context)
        {
            this.Url = $"/customers/{context.ClientContext.ClientId}/topup/auto?channel={OteloBaseRequest.Channel}";
            this.Method = System.Net.Http.HttpMethod.Delete;
            this.AuthRequired = true;
        }
    }

    public class TopupSingleCreateRequest : OteloBaseRequest
    {
        public TopupSingleCreateRequest(OperationContext context)
            : base(context)
        {
            var model = context.Model as TopupSingleCreate;
            this.Model = model;
            this.Url = $"/customers/{context.ClientContext.ClientId}/topup/single?channel={OteloBaseRequest.Channel}";
            this.Method = System.Net.Http.HttpMethod.Post;
            this.AuthRequired = true;
        }
    }
}
