namespace Light.Easy.Tivano.Domain.Request
{
    using System.Collections.Generic;
    using System.Net;
    using System.Xml.Serialization;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.BusinessLogic;
    using Light.Easy.Tivano.Domain.XMLrequests;
    using static Light.Easy.Domain.Common.Constants;

    public class ActivationOrderActivateRequest : ApiRequest
    {
        public ActivationOrderActivateRequest(OperationContext context, string externalId)
        {
            this.Method = System.Net.Http.HttpMethod.Post;
            var xmlData = string.Empty;
            var request = Light.Easy.Tivano.Domain.XMLrequests.ActivationOrderActivateRequest.mapOrderToXML();
            XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, string.Empty);
            xmlData = request.Serialize<Light.Easy.Tivano.Domain.XMLrequests.ActivationOrderActivateRequest>(ns);
        
            this.Model = xmlData;
            this.Headers.Add(HttpHeaders.ContentType, HttpContentType.ApplicationXML);
            this.Url = "orderstatus/97564551/" + externalId;
            this.Operation = context;

            this.SuccessCodes = new List<int>()
            {
                (int) HttpStatusCode.OK,
                (int) HttpStatusCode.NotAcceptable,
                (int) HttpStatusCode.RedirectMethod
            };
        }
    }
}
