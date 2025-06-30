namespace Light.Easy.Srg.Domain.Classes.DTO.External.Requests
{
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Security;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;

    public class GetAvailabilityRequest : ApiRequest
    {
        public GetAvailabilityRequest(OperationContext context)
        {
            Method = HttpMethod.Get;
            var m = context.Model as Easy.Domain.Shared.Models.Address;

            Url = $"/products-with-details/{Void}/{m.Zip}/{m.City}/{m.Street}/" + WebUtility.UrlEncode(m.Nr) + WebUtility.UrlEncode(m.Nre);
            Operation = context;

            SuccessCodes = new List<int>()
            {
                (int)HttpStatusCode.OK
            };
        }
    }
}
