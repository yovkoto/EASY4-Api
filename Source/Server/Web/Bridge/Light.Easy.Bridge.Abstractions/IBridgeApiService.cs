namespace Light.Easy.Bridge.Abstractions
{
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;

    public interface IBridgeApiService
    {
        IApiResponse<D> Run<T, D>(IApiRequest request)
            where T : IApiResponse<D>, new()
            where D : class, new();

        Task<ConcurrentBag<IApiResponse<D>>> RunParallelAsync<T, D>(List<IApiRequest> request)
            where T : IApiResponse<D>, new()
            where D : class, new();
    }
}