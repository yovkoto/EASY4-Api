namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;


    public class BEWprintRequest : OteloBaseRequest
    {
        public BEWprintRequest(OperationContext context, string msisdn)
            : base(context)
        {
            this.Url = $"/customers/{msisdn}/documents/templates/BEW_Selfcare";
            this.Method = HttpMethod.Post;
            this.IsLegacy = false;
            this.AuthRequired = true;
            var model = context.Model as BEWprintRequestModel;

            this.SuccessCodes = new List<int>()
            {
                (int)HttpStatusCode.OK,
            };

            this.Model = model;
        }
    }
}
