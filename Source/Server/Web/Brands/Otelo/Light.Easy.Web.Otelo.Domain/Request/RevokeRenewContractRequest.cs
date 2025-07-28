namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model.Legacy;
    using System.Net.Http;

    public class RevokeRenewContractRequest : OteloBaseRequest
    {
        public RevokeRenewContractRequest(OperationContext context, HttpMethod method, string url = null)
            : base(context)
        {
            var m = context.Model as RevokeRenewContract;
            this.IsLegacy = true;
            this.Method = method;
            if (this.Method == HttpMethod.Get)
            {
                this.AuthRequired = true;
            }

            this.Url = $"/customer/{m.Msisdn}/revoke-renew-contract/{m.Void}";
        }
    }
}
