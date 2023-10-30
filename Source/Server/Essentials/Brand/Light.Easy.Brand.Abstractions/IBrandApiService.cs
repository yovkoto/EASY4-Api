namespace Light.Easy.Brand.Abstractions
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IBrandApiService
    {
        IApiResponse<D> Run<T, D>(IApiRequest request, Guid? KId = null)
            where T : IApiResponse<D>, new()
            where D : class, new();

        Task<IApiResponse<D>> RunAsync<T, D>(IApiRequest request)
            where T : IApiResponse<D>, new()
            where D : class, new();

        Task<ConcurrentBag<IApiResponse<D>>> RunParallelAsync<T, D>(List<IApiRequest> request)
            where T : IApiResponse<D>, new()
            where D : class, new();
    }
}
