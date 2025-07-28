namespace Light.Easy.Brand.Abstractions
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Security;
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Net;
    using System.Threading.Tasks;

    public interface IBrandApiService
    {
        /// <summary>
        /// Will execute an <see cref="IApiRequest"/> with automatic logging.
        /// </summary>
        /// <typeparam name="T"><see cref="T"/>.</typeparam>
        /// <typeparam name="D"><see cref="D"/>.</typeparam>
        /// <param name="request">The request for the task <see cref="IApiRequest"/>.</param>
        /// <param name="KId">The id used to combine kibana and the process.</param>
        /// <returns>Object of type <see cref="IApiResponse"/>.</returns>
        IApiResponse<D> Run<T, D>(IApiRequest request, Guid? KId = null)
            where T : IApiResponse<D>, new()
            where D : class, new();

        Task<HttpWebResponseWithBody> RunAsync(HttpWebRequest request, string serializedBody, EasyPrincipal principal);

        Task<IApiResponse<D>> RunAsync<T, D>(IApiRequest request)
            where T : IApiResponse<D>, new()
            where D : class, new();

        Task<ConcurrentBag<IApiResponse<D>>> RunParallelAsync<T, D>(List<IApiRequest> request)
            where T : IApiResponse<D>, new()
            where D : class, new();

        Task<NetResult> RunLogAsync(NetRequest request, OperationContext operation = null);

        NetResult RunLog(NetRequest request, OperationContext operation = null);
    }
}
