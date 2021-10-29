namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model.Legacy;
    using System.Net.Http;

    public class TerminateContractRequest : OteloBaseRequest
    {
        public TerminateContractRequest(OperationContext context, string url = null) : base(context)
        {
            var m = context.Model as TerminateContract;
            this.IsLegacy = true;
            this.Url = $"/customer/{m.Msisdn}/terminate-contract";
            this.Method = HttpMethod.Get;
            this.AuthRequired = true;
            //this.Model = new ImeiRegistration()
        }
    }
}
