namespace Light.Easy.Fibre.Domain.Classes.DTO.External.Requests
{
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Fibre.Domain.Classes.DTO.Own.Requests;
    using System.Collections.Generic;
    using System.Net;

    public class ValidateOrderConstraintsApiRequest : ApiRequest
    {
        public ValidateOrderConstraintsApiRequest(OperationContext context)
        {
            Method = HttpMethod.Put;

            var m = context.Model as ValidateOrderConstraintsRequest;

            Model = m.SerializeToXmlString().Normalize();

            Url = $"/order-constraints/{Void}/";

            SuccessCodes = new List<int>()
            {
                (int)HttpStatusCode.OK
            };
        }
    }
}
