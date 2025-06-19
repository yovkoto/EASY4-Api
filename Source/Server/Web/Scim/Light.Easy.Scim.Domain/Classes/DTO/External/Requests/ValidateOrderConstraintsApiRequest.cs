namespace Light.Easy.Scim.Domain.Classes.DTO.External.Requests
{
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Requests;

    public class ValidateOrderConstraintsApiRequest : ApiRequest
    {
        public ValidateOrderConstraintsApiRequest(OperationContext context)
        {
            Method = HttpMethod.Put;

            //TODO: MS: Kept just in case we need to call some external service;
#if false
            var m = context.Model as ValidateOrderConstraintsRequest;

            Model = m.SerializeToXmlString().Normalize();

            Url = $"/order-constraints/{Void}/";
#endif

            SuccessCodes = new List<int>()
            {
                (int)HttpStatusCode.OK
            };
        }
    }
}
