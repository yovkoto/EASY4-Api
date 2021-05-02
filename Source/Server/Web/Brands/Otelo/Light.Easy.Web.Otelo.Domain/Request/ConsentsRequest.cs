namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Otelo.Domain.Model.Consent;
    using System.Net.Http;

    public class ConsentsRequest : OteloBaseRequest
    {
        public ConsentsRequest(OperationContext operation) : base(operation)
        {
            this.Url = $"/consents/?channel={OteloBaseRequest.Channel}";// &retailerId={operation.principal.VoId}";
            this.Method = HttpMethod.Get;
        }
    }

    public class ConsentsUpdateRequest : OteloBaseRequest
    {
        public ConsentsUpdateRequest(OperationContext context, string msisdn) : base(context)
        {
            this.Url = $"/customers/{msisdn}/consents?channel={OteloBaseRequest.Channel}";
            this.Method = HttpMethod.Patch;
            this.Model = context.Model as CustomerConsents;
            this.AuthRequired = true;
        }
    }
}
