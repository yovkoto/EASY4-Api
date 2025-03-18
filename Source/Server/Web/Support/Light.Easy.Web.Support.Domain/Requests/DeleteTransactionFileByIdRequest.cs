namespace Light.Easy.Web.Support.Domain.Requests
{
    using Light.Easy.Web.Support.Domain.Config;
    using static Light.Easy.Domain.Common.Constants;

    public class DeleteTransactionFileByIdRequest : TrnManagerBaseRequest
    {
        public DeleteTransactionFileByIdRequest(string transactionId, string fileId)
        {
            this.Url = $"{ConfigHelper.GetApiBaseUrl()}/tm/api/transaction/{transactionId}/file/{fileId}";

            this.NoBrandRelatedRequest = true;

            this.Method = System.Net.Http.HttpMethod.Delete;

            this.Headers.Add(HttpHeaders.Authorization, $"Bearer {ConfigHelper.GetApiAuthToken()}");
        }
    }
}
