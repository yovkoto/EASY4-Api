namespace Light.Easy.Web.Support.Domain.Requests
{
    using Light.Easy.Web.Support.Domain.Config;

    public class GetTransactionByIdRequest : TrnManagerBaseRequest
    {
        public GetTransactionByIdRequest(string transactionId)
        {
            this.Url = $"{ConfigHelper.GetApiBaseUrl()}/tm/api/transaction/{transactionId}";

            this.NoBrandRelatedRequest = true;

            this.Method = System.Net.Http.HttpMethod.Get;

            this.AuthRequired = true;
        }
    }
}
