namespace Light.Easy.Web.Support.Domain.Requests
{
    using Light.Easy.Web.Support.Domain.Config;
    using Light.Easy.Web.Support.Domain.Models;

    public class AddTransactionRequest : TrnManagerBaseRequest
    {
        public AddTransactionRequest(TransactionModel transaction)
        {
            this.Url = $"{ConfigHelper.GetApiBaseUrl()}/tm/api/transaction";

            this.NoBrandRelatedRequest = true;

            this.Method = System.Net.Http.HttpMethod.Post;

            this.AuthRequired = true;

            this.Model = transaction;
        }
    }
}
