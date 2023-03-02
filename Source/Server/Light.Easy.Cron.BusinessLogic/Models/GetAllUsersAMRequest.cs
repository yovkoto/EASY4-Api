namespace Light.Easy.Cron.BusinessLogic.Models
{
    using Light.Easy.Brand.BusinessLogic;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class GetAllUsersAMRequest : ApiRequest
    {
        public GetAllUsersAMRequest(string url, string token)
        {
            this.AuthRequired = false;
            this.Url = url;
            this.Method = System.Net.Http.HttpMethod.Get;
            this.noBrandRelatedRequest = true;
            this.Operation = new Domain.Security.OperationContext();
            this.Headers = new Dictionary<string, string>();
            this.Headers.Add("Authorization", token);
        }
    }
}
