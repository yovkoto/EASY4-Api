namespace Light.Easy.Web.Support.Domain.Responses
{
    using Light.Easy.Brand.Abstractions;

    public class TransactionResponse<T> : TrnManagerBaseResponse, IApiResponse<T>
        where T : class, new()
    {
        public bool Success { get; set; }

        public new T? Data { get; set; }

        public string? ErrorMessage { get; set; }
    }
}
