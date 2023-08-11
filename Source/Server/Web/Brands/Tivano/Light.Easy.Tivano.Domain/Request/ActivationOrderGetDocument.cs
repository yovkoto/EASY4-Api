namespace Light.Easy.Tivano.Domain.Request
{
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;

    using System.Text;
    using static Light.Easy.Domain.Common.Constants;

    public class ActivationOrderGetDocument : ApiRequest
    {
        public ActivationOrderGetDocument(OperationContext context, ProcessDTO process, string externalId)
        {
            this.Method = HttpMethod.Get;
            this.Url = "orderform/97564551/" + externalId;
            //this.Headers.Add(HttpHeaders.ContentType, HttpContentType.ApplicationFormUrlEncoded);
            this.Operation = context;
            this.Model = new { };
            this.SuccessCodes = new List<int>() { (int)HttpStatusCode.OK };
        }
    }
}
