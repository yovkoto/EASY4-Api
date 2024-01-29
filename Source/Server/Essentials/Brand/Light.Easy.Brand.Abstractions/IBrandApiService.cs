namespace Light.Easy.Brand.Abstractions
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Net;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;

    public interface IBrandApiService
    {
        IApiResponse<D> Run<T, D>(IApiRequest request, Guid? KId = null)
            where T : IApiResponse<D>, new()
            where D : class, new();

        Task<WebResponse> RunAsync(HttpWebRequest request, string serializedBody, EasyPrincipal principal);

        Task<IApiResponse<D>> RunAsync<T, D>(IApiRequest request)
            where T : IApiResponse<D>, new()
            where D : class, new();

        Task<ConcurrentBag<IApiResponse<D>>> RunParallelAsync<T, D>(List<IApiRequest> request)
            where T : IApiResponse<D>, new()
            where D : class, new();
    }
}
