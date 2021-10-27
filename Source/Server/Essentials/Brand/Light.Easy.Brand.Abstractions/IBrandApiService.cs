namespace Light.Easy.Brand.Abstractions
{
    using System.Net.Http;
    using System.Threading.Tasks;

    public interface IBrandApiService
    {
        IApiResponse<D> Run<T, D>(IApiRequest request)
            where T : IApiResponse<D>, new()
            where D : new();

        Task<IApiResponse<D>> RunAsync<T, D>(IApiRequest request)
            where T : IApiResponse<D>, new()
            where D : new();


        HttpResponseMessage RunHttpClient(IApiRequest request);
        Task DownloadFile(IApiRequest request);

    }
}
