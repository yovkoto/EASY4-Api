namespace Light.Easy.Web.Support.Domain.Requests
{
    using Light.Easy.Web.Support.Domain.Config;
    using static Light.Easy.Domain.Common.Constants;

    public class AddTransactionListRequest : TrnManagerBaseRequest
    {
        public AddTransactionListRequest(string transactions)
        {
            this.Url = $"{ConfigHelper.GetApiBaseUrl()}/tm/api/transaction/list";

            this.NoBrandRelatedRequest = true;

            this.Method = System.Net.Http.HttpMethod.Post;

            this.Headers.Add(HttpHeaders.Authorization, $"Bearer {ConfigHelper.GetApiAuthToken()}");

            this.Model = transactions;
        }
    }
}
