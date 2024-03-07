namespace Light.Easy.Tivano.Domain.Request
{
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;

    public class ActivationOrderGetDocument : ApiRequest
    {
        public ActivationOrderGetDocument(OperationContext context, ProcessDTO process, string externalId)
        {
            this.Method = HttpMethod.Get;
            this.Url = "orderform/" + context.Principal.FnVoid + "/" + externalId;

            // this.Headers.Add(HttpHeaders.ContentType, HttpContentType.ApplicationFormUrlEncoded);
            this.Operation = context;
            this.Model = new { };
            this.SuccessCodes = new List<int>() { (int)HttpStatusCode.OK };
        }
    }
}
