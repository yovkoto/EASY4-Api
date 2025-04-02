namespace Light.Easy.Web.Support.Domain.Requests
{
    using Light.Easy.Web.Support.Domain.Config;

    public class DeleteTransactionFileByIdRequest : TrnManagerBaseRequest
    {
        public DeleteTransactionFileByIdRequest(string transactionId, string fileId, string url)
        {
            this.Url = $"{url}/tm/api/transaction/{transactionId}/file/{fileId}";

            this.NoBrandRelatedRequest = true;

            this.Method = System.Net.Http.HttpMethod.Delete;

            this.AuthRequired = true;
        }
    }
}
