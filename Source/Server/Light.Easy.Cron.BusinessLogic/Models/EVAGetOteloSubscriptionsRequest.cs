namespace Light.Easy.Cron.BusinessLogic.Models
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class EVAGetOteloSubscriptionsRequest : ApiRequest
    {
        public EVAGetOteloSubscriptionsRequest(string url)
        {
            this.AuthRequired = false;
            this.Url = url;
            this.Method = System.Net.Http.HttpMethod.Get;
            this.noBrandRelatedRequest = true;
            this.Headers = new Dictionary<string, string>();

        }
    }
}
