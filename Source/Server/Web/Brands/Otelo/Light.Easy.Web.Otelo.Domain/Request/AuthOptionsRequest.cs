namespace Light.Easy.Web.Otelo.Domain.Request
{
    using System.Net.Http;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Security;

    public class AuthOptionsRequest : OteloBaseRequest
    {
        public AuthOptionsRequest(OperationContext context)
            : base(context)
        {
            CustomerLogin data = this.Operation.Model as CustomerLogin;
            this.Url = $"/customers/{data.Username}/authorization/auth-options?channel={Channel}";
            this.AuthRequired = true;
            this.Method = HttpMethod.Get;
        }
    }
}
