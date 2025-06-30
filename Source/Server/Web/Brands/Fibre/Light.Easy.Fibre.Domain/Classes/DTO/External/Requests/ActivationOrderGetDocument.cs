namespace Light.Easy.Fibre.Domain.Classes.DTO.External.Requests
{
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;

    public class ActivationOrderGetDocument : ApiRequest
    {
        public ActivationOrderGetDocument(OperationContext context, ProcessDTO process, string externalId)
        {
            Method = HttpMethod.Get;
            Url = "orderform/" + context.Principal.FnVoid + "/" + externalId;

            // this.Headers.Add(HttpHeaders.ContentType, HttpContentType.ApplicationFormUrlEncoded);
            Operation = context;
            Model = new { };
            SuccessCodes = new List<int>() { (int)HttpStatusCode.OK };
        }
    }
}
