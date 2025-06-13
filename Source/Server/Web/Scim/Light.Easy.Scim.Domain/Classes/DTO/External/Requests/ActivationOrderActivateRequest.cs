namespace Light.Easy.Scim.Domain.Classes.DTO.External.Requests
{
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Xml.Serialization;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using static Light.Easy.Domain.Common.Constants;

    public class ActivationOrderActivateRequest : ApiRequest
    {
        public ActivationOrderActivateRequest(OperationContext context, string externalId)
        {
            Method = HttpMethod.Post;
            var xmlData = string.Empty;
            var request = XML.ActivationOrderActivateRequest.mapOrderToXML();
            XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, string.Empty);
            xmlData = request.Serialize(ns);

            Model = xmlData;
            Headers.Add(HttpHeaders.ContentType, HttpContentType.ApplicationXML);
            Url = "orderstatus/" + context.Principal.FnVoid + "/" + externalId;
            Operation = context;

            SuccessCodes = new List<int>()
            {
                (int)HttpStatusCode.OK,
                (int)HttpStatusCode.NotAcceptable,
                (int)HttpStatusCode.RedirectMethod
            };
        }
    }
}
