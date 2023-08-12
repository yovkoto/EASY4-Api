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

    public class ActivationOrderPrintRequest : ApiRequest
    {
        public ActivationOrderPrintRequest(OperationContext context, ProcessDTO process, ContainerCache cache)
        {
            this.Method = System.Net.Http.HttpMethod.Put;
            var m = process;
            string xmlData = string.Empty;

            var mappedOrderToXML = ActivationOrderPrintRequestXML.MapOrderToXML(m, context.Principal, cache);
            XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, string.Empty);
            xmlData = mappedOrderToXML.Serialize<ActivationOrderPrintRequestXML>(ns);
            this.Model = xmlData;
            this.Headers.Add(HttpHeaders.ContentType, HttpContentType.ApplicationXML);

            // this.Url = "/validate-order/" + context.Principal.VoId;
            this.Url = "order/97564551"; // for now hardcoded it does not work with 99999999 or most voids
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
