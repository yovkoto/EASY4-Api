namespace Light.Easy.Brand.Abstractions
{
    using System.Threading.Tasks;

    public interface IBrandApiService
    {
        IApiResponse<D> Run<T, D>(IApiRequest request)
            where T : IApiResponse<D>, new()
            where D : new();

        Task<IApiResponse<D>> RunAsync<T, D>(IApiRequest request)
            where T : IApiResponse<D>, new()
            where D : new();
    }
}
