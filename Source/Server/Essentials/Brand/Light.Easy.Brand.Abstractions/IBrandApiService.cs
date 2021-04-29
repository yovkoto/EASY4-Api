using System.Threading.Tasks;

namespace Light.Easy.Brand.Abstractions
{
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
