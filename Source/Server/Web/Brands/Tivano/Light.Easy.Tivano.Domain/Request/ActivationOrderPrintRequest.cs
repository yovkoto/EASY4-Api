namespace Light.Easy.Tivano.Domain.Request
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Xml.Serialization;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.BusinessLogic;
    using Light.Easy.Tivano.Domain.XMLrequests;
    using Light.Easy.Web.EPM.Domain;
    using static Light.Easy.Domain.Common.Constants;

    public class ActivationOrderPrintRequest : ApiRequest
    {
        public ActivationOrderPrintRequest(OperationContext context, ProcessDTO process, BrandDTO tivanoCache)
        {
            this.Method = System.Net.Http.HttpMethod.Put;
            var m = process;
            string xmlData = string.Empty;

            var mappedOrderToXML = ActivationOrderPrintRequestXML.MapOrderToXML(m, context.Principal, tivanoCache);
            XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, string.Empty);
            xmlData = mappedOrderToXML.Serialize<ActivationOrderPrintRequestXML>(ns);
            this.Model = xmlData;
            this.Headers.Add(HttpHeaders.ContentType, HttpContentType.ApplicationXML);

            var settings = Easy.Domain.Common.Context.ContainerContext.Current.Configuration
                .Local.Interfaces.Where(x => x.Id == InterfaceKeys.ApiBrand).First();

            this.Url = "order/" + (context.Principal.ConfigRules.HasFlag(EConfigRules.UseTivanoFnVoid) ? settings.Username : context.Principal.FnVoid);
            this.Operation = context;

            this.SuccessCodes = new List<int>()
            {
                (int)HttpStatusCode.OK,
                (int)HttpStatusCode.NotAcceptable,
                (int)HttpStatusCode.RedirectMethod
            };
        }
    }
}
