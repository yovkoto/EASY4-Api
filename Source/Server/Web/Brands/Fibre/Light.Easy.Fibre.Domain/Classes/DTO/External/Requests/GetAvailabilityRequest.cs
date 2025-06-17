namespace Light.Easy.Fibre.Domain.Classes.DTO.External.Requests
{
    using System.Collections.Generic;
    using System.Net;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;

    public class GetAvailabilityRequest : ApiRequest
    {
        public GetAvailabilityRequest(OperationContext context)
        {
            Method = HttpMethod.Get;
            var m = context.Model as Easy.Domain.Shared.Models.Address;
            Url = $"/products-with-details/{Void}/{m.Zip}/{m.City.TransformForwardSlashes()}/{m.Street.TransformForwardSlashes()}/" + m.Nr + m.Nre.TransformForwardSlashes();
            Operation = context;

            SuccessCodes = new List<int>()
            {
                (int)HttpStatusCode.OK
            };
        }
    }
}
