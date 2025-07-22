namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model.Legacy;
    using System.Net.Http;

    public class TerminateContractRequest : OteloBaseRequest
    {
        public TerminateContractRequest(OperationContext context, HttpMethod method, string url = null)
            : base(context)
        {
            this.Method = method;
            this.IsLegacy = true;
            if (this.Method == HttpMethod.Get)
            {
                this.AuthRequired = true;
                var m = context.Model as TerminateContractGet;
                this.Url = $"/customer/{m.Msisdn}/terminate-contract";
            }
            else
            {
                var m = context.Model as TerminateContractPut;
                this.Url = $"/customer/{m.Msisdn}/terminate-contract";
            }
        }
    }
}
