namespace Light.Easy.Fibre.Domain.Classes.DTO.External.Requests
{
    using System.Collections.Generic;
    using System.Net;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Fibre.Domain.Classes.DTO.External.Requests.XML;
    using Light.Easy.Fibre.Domain.Classes.DTO.Own.Requests;

    public class ValidateOrderApiRequest : ApiRequest
    {
        public ValidateOrderApiRequest(OperationContext context)
        {
            Method = HttpMethod.Put;

            var m = context.Model as ValidateOrderRequest;

            Model = m.SerializeToXmlString().Normalize();

            Url = $"/order-constraints/{m.Void}/";

            SuccessCodes = new List<int>()
            {
                (int)HttpStatusCode.OK
            };
        }
    }
}
