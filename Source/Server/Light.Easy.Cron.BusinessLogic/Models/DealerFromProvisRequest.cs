namespace Light.Easy.Cron.BusinessLogic.Models
{
    using Light.Easy.Brand.BusinessLogic;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class DealerFromProvisRequest : ApiRequest
    {
        public DealerFromProvisRequest(string url, string token, bool tokenNeeded)
        {
            this.AuthRequired = false;
            this.Url = url;
            this.Method = System.Net.Http.HttpMethod.Get;
            this.noBrandRelatedRequest = true;
            this.Operation = new Domain.Security.OperationContext();
            if (tokenNeeded)
            {
                this.Headers = new Dictionary<string, string>();
                this.Headers.Add("Authorization", token);
            }
        }
    }
}
