namespace Light.Easy.Cron.BusinessLogic.Models
{
    using System.Collections.Generic;
    using Light.Easy.Brand.BusinessLogic;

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
