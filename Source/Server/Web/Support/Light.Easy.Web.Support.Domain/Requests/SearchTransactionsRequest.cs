namespace Light.Easy.Web.Support.Domain.Requests
{
    using Light.Easy.Web.Support.Domain.Config;
    using Light.Easy.Web.Support.Domain.Filter;

    public class SearchTransactionsRequest : TrnManagerBaseRequest
    {
        public SearchTransactionsRequest(TransactionsFilterModel filter)
        {
            this.Url = $"{ConfigHelper.GetApiBaseUrl()}/tm/api/transaction/filter";

            this.NoBrandRelatedRequest = true;

            this.Method = System.Net.Http.HttpMethod.Post;

            this.AuthRequired = true;

            this.Model = filter;
        }
    }
}
