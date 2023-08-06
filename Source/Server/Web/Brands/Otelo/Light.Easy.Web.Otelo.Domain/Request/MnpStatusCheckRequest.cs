namespace Light.Easy.Web.Otelo.Domain.Request
{
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model.Mnp;

    public class MnpStatusCheckRequest : OteloBaseRequest
    {
        public MnpStatusCheckRequest(OperationContext context, string msisdn)
            : base(context)
        {
            this.Url = $"/mnp-info/{msisdn}?channel={OteloBaseRequest.Channel}";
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
