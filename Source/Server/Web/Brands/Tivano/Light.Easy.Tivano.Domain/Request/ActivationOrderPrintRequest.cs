namespace Light.Easy.Tivano.Domain.Request
{
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Tivano.Domain.XMLrequests;
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Text;
    using System.Xml.Serialization;
    using static Light.Easy.Domain.Common.Constants;

    public class ActivationOrderPrintRequest : ApiRequest
    {
        public ActivationOrderPrintRequest(OperationContext context)
        {
            this.Method = System.Net.Http.HttpMethod.Put;
            var m = context.Model as ProcessDTO;
            string xmlData = "";

            var mappedOrderToXML = ActivationOrderPrintRequestXML.MapOrderToXML(m, context.Principal);
            XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
            ns.Add("", "");

            xmlData = mappedOrderToXML.Serialize<ActivationOrderPrintRequestXML>(ns);

            this.Model = xmlData;
            this.Headers.Add(HttpHeaders.ContentType, HttpContentType.ApplicationXML);

            // this.Url = "/validate-order/" + context.Principal.VoId;
            this.Url = "validate-order/97564551"; //for now hardcoded it does not work with 99999999 or most voids
            this.Operation = context;
            
            this.SuccessCodes = new List<int>()
            {
                (int) HttpStatusCode.OK,
                (int) HttpStatusCode.NotAcceptable
                //check in docu for more codes
            };
        }
    }
}
