namespace Light.Easy.Web.Support.Domain.Requests
{
    using Light.Easy.Web.Support.Domain.Config;
    using Light.Easy.Web.Support.Domain.Models;
    using static Light.Easy.Domain.Common.Constants;

    public class AddTransactionHistoryByIdRequest : TrnManagerBaseRequest
    {
        public AddTransactionHistoryByIdRequest(string transactionId, TransactionHistoryModel transactionHistory)
        {
            this.Url = $"{ConfigHelper.GetApiBaseUrl()}/tm/api/history/{transactionId}";

            this.NoBrandRelatedRequest = true;

            this.Method = System.Net.Http.HttpMethod.Post;

            this.Headers.Add(HttpHeaders.Authorization, $"Bearer {ConfigHelper.GetApiAuthToken()}");

            this.Model = transactionHistory;
        }
    }
}
