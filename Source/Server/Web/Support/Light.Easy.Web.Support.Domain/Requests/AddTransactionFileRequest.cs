namespace Light.Easy.Web.Support.Domain.Requests
{
    using Light.Easy.Web.Support.Domain.Config;
    using Light.Easy.Web.Support.Domain.Models;

    public class AddTransactionFileRequest : TrnManagerBaseRequest
    {
        public AddTransactionFileRequest(string transactionId, FileModel file)
        {
            this.Url = $"{ConfigHelper.GetApiBaseUrl()}/tm/api/transaction/{transactionId}/file";

            this.NoBrandRelatedRequest = true;

            this.Method = System.Net.Http.HttpMethod.Put;

            this.AuthRequired = true;

            this.Model = file;
        }
    }
}
