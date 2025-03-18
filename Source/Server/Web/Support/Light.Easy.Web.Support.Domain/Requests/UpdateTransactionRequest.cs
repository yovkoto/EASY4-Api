namespace Light.Easy.Web.Support.Domain.Requests
{
    using Light.Easy.Web.Support.Domain.Config;
    using Light.Easy.Web.Support.Domain.Models;
    using static Light.Easy.Domain.Common.Constants;

    public class UpdateTransactionRequest : TrnManagerBaseRequest
    {
        public UpdateTransactionRequest(TransactionModel transaction)
        {
            this.Url = $"{ConfigHelper.GetApiBaseUrl()}/tm/api/transaction/{transaction.Id}";

            this.NoBrandRelatedRequest = true;

            this.Method = System.Net.Http.HttpMethod.Put;

            this.Headers.Add(HttpHeaders.Authorization, $"Bearer {ConfigHelper.GetApiAuthToken()}");

            this.Model = transaction;
        }
    }
}
