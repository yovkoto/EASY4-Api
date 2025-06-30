namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model.Mnp;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;

    public class MnpStatusCheckRequest : OteloBaseRequest
    {
        public MnpStatusCheckRequest(OperationContext context, string porting_msisdn)
            : base(context)
        {
            this.Url = $"/msisdn-info/{porting_msisdn}/mnp-in-status?channel={Channel}";
            this.Method = HttpMethod.Get;
            this.IsLegacy = false;
            var model = context.Model as MnpInfo;

            this.SuccessCodes = new List<int>()
            {
                (int)HttpStatusCode.OK,
            };

            this.Model = model;
        }
    }
}
