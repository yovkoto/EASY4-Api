namespace Light.Easy.Fibre.Domain.Classes.DTO.External.Requests
{
    using System.Collections.Generic;
    using System.Net;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Security;

    public class ValidateOrderRequest : ApiRequest
    {
        //TODO
        public ValidateOrderRequest(OperationContext context)
        {
            Method = HttpMethod.Put;
            var m = context.Model as Easy.Domain.Shared.Models.Address;

            // the value is no longer the fnvoid because of https://lightds.atlassian.net/browse/LDEV-1408
            Url = $"/validate-order/" + "97564551" + "/" + m.Zip + "/" + m.City + "/" + m.Street + "/" + m.Nr + m.Nre;
            Operation = context;

            SuccessCodes = new List<int>()
            {
                (int)HttpStatusCode.OK
            };
        }
    }
}
