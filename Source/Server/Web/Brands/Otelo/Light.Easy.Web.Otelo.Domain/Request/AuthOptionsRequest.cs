namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using System.Net.Http;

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
