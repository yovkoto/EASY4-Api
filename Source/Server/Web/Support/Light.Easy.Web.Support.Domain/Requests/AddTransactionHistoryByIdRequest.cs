namespace Light.Easy.Web.Support.Domain.Requests
{
    using Light.Easy.Web.Support.Domain.Config;
    using Light.Easy.Web.Support.Domain.Models;

    public class AddTransactionHistoryByIdRequest : TrnManagerBaseRequest
    {
        public AddTransactionHistoryByIdRequest(string transactionId, TransactionHistoryModel transactionHistory)
        {
            this.Url = $"{ConfigHelper.GetApiBaseUrl()}/tm/api/history/{transactionId}";

            this.NoBrandRelatedRequest = true;

            this.Method = System.Net.Http.HttpMethod.Post;

            this.AuthRequired = true;

            this.Model = transactionHistory;
        }
    }
}
