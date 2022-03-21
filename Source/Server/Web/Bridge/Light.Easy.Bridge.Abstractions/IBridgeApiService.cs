namespace Light.Easy.Bridge.Abstractions
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Bridge.Domain.Model;
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Threading.Tasks;

    //public interface IBridgeApiService
    //{
    //    IApiResponse<D> Run<T, D>(IApiRequest request)
    //        where T : IApiResponse<D>, new()
    //        where D : new();

    //    Task<ConcurrentBag<IApiResponse<D>>> RunAsync<T, D>(List<IApiRequest> request)
    //        where T : IApiResponse<D>, new()
    //        where D : new();
    //}
}