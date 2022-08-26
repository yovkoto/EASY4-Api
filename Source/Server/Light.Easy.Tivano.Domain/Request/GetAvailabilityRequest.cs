namespace Light.Easy.Tivano.Domain.Request
{
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Text;
    using static Light.Easy.Domain.Common.Constants;

    public class GetAvailabilityRequest : ApiRequest
    {
        public GetAvailabilityRequest(OperationContext context)
        {           
            this.Method = System.Net.Http.HttpMethod.Get;
            var m = context.Model as Easy.Domain.Shared.Models.Address;
            this.Url = $"/products-with-details/" + m.Void + "/" + m.Zip + "/" + m.City + "/" + m.Street + "/" + m.Nr;
            this.Operation = context;
           
            this.SuccessCodes = new List<int>()
            {
                (int) HttpStatusCode.OK
                //check in docu for more codes
            };  
        }
    }
}
