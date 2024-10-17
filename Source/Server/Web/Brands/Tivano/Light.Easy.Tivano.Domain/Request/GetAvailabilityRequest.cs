namespace Light.Easy.Tivano.Domain.Request
{
    using System.Collections.Generic;
    using System.Net;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Security;

    public class GetAvailabilityRequest : ApiRequest
    {
        public GetAvailabilityRequest(OperationContext context)
        {
            this.Method = System.Net.Http.HttpMethod.Get;
            var m = context.Model as Easy.Domain.Shared.Models.Address;

            // the value is no longer the fnvoid because of https://lightds.atlassian.net/browse/LDEV-1408
            this.Url = $"/products-with-details/" + "97564551" + "/" + m.Zip + "/" + m.City + "/" + m.Street + "/" + m.Nr + m.Nre;
            this.Operation = context;

            this.SuccessCodes = new List<int>()
            {
                (int)HttpStatusCode.OK
            };
        }
    }
}
