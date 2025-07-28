namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model.Legacy;
    using System.Net.Http;

    public class CancelChangeTariffRequest : OteloBaseRequest
    {
        public CancelChangeTariffRequest(OperationContext context, HttpMethod method, string url = null)
            : base(context)
        {
            var m = context.Model as CancelChangeTariff;
            this.Method = method;
            this.IsLegacy = true;
            if (this.Method == HttpMethod.Get)
            {
                this.AuthRequired = true;
            }

            this.Url = $"/customer/{m.Msisdn}/cancel-change-tariff/{m.Void}";
        }
    }
}
