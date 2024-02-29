namespace Light.Easy.Web.Otelo.Domain.Request
{
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model.Mnp;

    public class MnpStatusCheckRequest : OteloBaseRequest
    {
        public MnpStatusCheckRequest(OperationContext context, string msisdn, string brand = "otelo")
            : base(context)
        {
            this.Url = $"/brands/{brand}/msisdn-info/{msisdn}/mnp-in-status?channel={OteloBaseRequest.Channel}";
            this.Method = HttpMethod.Get;
            this.IsLegacy = true;
            var model = context.Model as MnpInfo;

            this.SuccessCodes = new List<int>()
            {
                (int)HttpStatusCode.OK,
            };

            this.Model = model;
        }
    }
}
