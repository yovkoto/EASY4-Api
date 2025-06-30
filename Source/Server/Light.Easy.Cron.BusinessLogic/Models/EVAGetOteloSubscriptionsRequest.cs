namespace Light.Easy.Cron.BusinessLogic.Models
{
    using Light.Easy.Brand.BusinessLogic;
    using System.Collections.Generic;

    public class EVAGetOteloSubscriptionsRequest : ApiRequest
    {
        public EVAGetOteloSubscriptionsRequest(string url)
        {
            this.AuthRequired = false;
            this.Url = url;
            this.Method = System.Net.Http.HttpMethod.Get;
            this.NoBrandRelatedRequest = true;
            this.Headers = new Dictionary<string, string>();
        }
    }
}
