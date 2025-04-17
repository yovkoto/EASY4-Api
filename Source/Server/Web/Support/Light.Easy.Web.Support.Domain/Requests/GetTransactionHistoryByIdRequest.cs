namespace Light.Easy.Web.Support.Domain.Requests
{
    public class GetTransactionHistoryByIdRequest : TrnManagerBaseRequest
    {
        public GetTransactionHistoryByIdRequest(string transactionId, string url)
        {
            this.Url = $"{url}/tm/api/history/{transactionId}";

            this.NoBrandRelatedRequest = true;

            this.Method = System.Net.Http.HttpMethod.Get;

            this.AuthRequired = true;
        }
    }
}
