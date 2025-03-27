namespace Light.Easy.Web.Support.Domain.Requests
{
    using Light.Easy.Web.Support.Domain.Config;

    public class AddTransactionListRequest : TrnManagerBaseRequest
    {
        public AddTransactionListRequest(string transactions)
        {
            this.Url = $"{ConfigHelper.GetApiBaseUrl()}/tm/api/transaction/list";

            this.NoBrandRelatedRequest = true;

            this.Method = System.Net.Http.HttpMethod.Post;

            this.AuthRequired = true;

            this.Model = transactions;
        }
    }
}
