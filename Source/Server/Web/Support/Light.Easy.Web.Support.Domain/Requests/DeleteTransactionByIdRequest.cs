namespace Light.Easy.Web.Support.Domain.Requests
{
    using Light.Easy.Web.Support.Domain.Config;
    using static Light.Easy.Domain.Common.Constants;

    public class DeleteTransactionByIdRequest : TrnManagerBaseRequest
    {
        public DeleteTransactionByIdRequest(string transactionId)
        {
            this.Url = $"{ConfigHelper.GetApiBaseUrl()}/tm/api/transaction/{transactionId}";

            this.NoBrandRelatedRequest = true;

            this.Method = System.Net.Http.HttpMethod.Delete;

            this.Headers.Add(HttpHeaders.Authorization, $"Bearer {ConfigHelper.GetApiAuthToken()}");
        }
    }
}
