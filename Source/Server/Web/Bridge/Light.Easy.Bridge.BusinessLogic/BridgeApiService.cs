namespace Light.Easy.Bridge.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Bridge.Abstractions;
    using Light.Easy.Bridge.Domain.Model;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Web.Log.Domain;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    //public class BridgeApiService : IBrandApiService
    //{
    //    private readonly IBus bus;
    //    private readonly ILogger<BridgeApiService> logger;

    //    public BridgeApiService(IBus bus, ILogger<BridgeApiService> logger)
    //    {
    //        if (bus == null)
    //        {
    //            bus = Bus.Factory.CreateUsingRabbitMq(rmq =>
    //            {
    //                rmq.Host("localhost", host =>
    //                {
    //                    host.Username("guest");
    //                    host.Password("guest");
    //                });
    //            });
    //        }

    //        this.logger = logger;

    //        this.bus = bus;
    //    }

    //    public async Task<ConcurrentBag<IApiResponse<D>>> RunAsync<T, D>(List<IApiRequest> request)
    //        where T : IApiResponse<D>, new()
    //        where D : new()
    //    {
    //        ConcurrentBag<IApiResponse<D>> resultCollection = new ConcurrentBag<IApiResponse<D>>();
    //        var options = new ParallelOptions { MaxDegreeOfParallelism = 5 };
    //        var t = await Task.Run(() =>
    //        {
    //            ParallelLoopResult result = Parallel.ForEach(request, options, item =>
    //            {
    //                resultCollection.Add(this.Run<T, D>(item));
    //            });
    //            return resultCollection;
    //        });
    //        return t;
    //    }

    //    public IApiResponse<D> Run<T, D>(IApiRequest request)
    //        where T : IApiResponse<D>, new()
    //        where D : new()
    //    {
    //        var log = new LogWebRequest();

    //        var netRequest = this.PrepareRequest(request);

    //        var nr = NetHelper.Run(netRequest);
    //        if (this.logger != null)
    //            this.logger.LogInformation("net: " + netRequest.Url);

    //        var response = this.Process<T, D>(nr, request);

    //        //todo: wrap smarter
    //        log.Url = nr.Request.Url;
    //        log.OperationId = request.Operation.Id;
    //        log.ParentId = request.Operation.ParentId;
    //        log.Container = ContainerContext.Current.Configuration.AppKey;
    //        log.Username = request.Operation.Principal?.Identity.Name;
    //        log.ResponseHeaders = response.GetHeaders();
    //        log.RequestHeaders = request.GetHeaders();
    //        log.Request = request.Model == null ? null : JsonConvert.SerializeObject(request.Model);
    //        log.Response = nr.Raw; // we log here the raw response from the api
    //        log.Ended = DateTime.Now;
    //        log.HttpCode = (int)nr.StatusCode;
    //        log.Method = request.Method.ToString();

    //        if (response.Error != null && response.Error.Detail != null)
    //        {
    //            log.DetailCode = response.Error.Detail.Code;
    //        }

    //        this.bus.Publish<LogWebRequest>(log, x =>
    //        {
    //            if (request.Operation.Principal != null)
    //            {
    //                x.Headers.Set(Constants.Security.Token, EasyPrincipal.GetToken(request.Operation.Principal));
    //            }
    //        });

    //        return response;
    //    }

    //    private NetRequest PrepareRequest(IApiRequest request)
    //    {
    //        var brandApi = ContainerContext.Current.Configuration
    //            .Local.Interfaces.Where(x => x.Id == InterfaceKeys.ApiBridge).First();

    //        string url = brandApi.Url;

    //        var nr = new NetRequest()
    //        {
    //            Url = NetPath.Combine(url, request.Url),
    //            Data = request.Model,
    //            Method = request.Method,
    //            Headers = request.Headers,
    //            Credentials = string.IsNullOrEmpty(brandApi.Username) ? null : new NetCredentials()
    //            {
    //                Username = brandApi.Username,
    //                Password = brandApi.Password
    //            }
    //        };

    //        return nr;
    //    }

    //    private IApiResponse<D> Process<T, D>(NetResult result, IApiRequest request)
    //        where T : IApiResponse<D>, new()
    //        where D : new()
    //    {
    //        var response = new T();
    //        try
    //        {
    //            if (request.SuccessCodes.ToList().Contains((int)result.StatusCode))
    //            {
    //                response.Ok = true;
    //                response.Result = result;
    //            }
    //            else
    //            {
    //                //todo: handle smarter ... details is object or string
    //                try
    //                {

    //                    response.Error = new ApiError()
    //                    {
    //                        Detail = new ApiErrorDetail
    //                        {
    //                            Text = result.Raw
    //                        },
    //                        Inner = result.Request.Data, // Put this when all the contollers shows onliy text of erro -this is good to put in save not to give back to client
    //                        Status = Convert.ToInt32(result.StatusCode)
    //                    };

    //                    if (response.Data == null)
    //                    {
    //                        response.Data = new D();

    //                        ((IContainsError)response.Data)
    //                            .AppendError(new Easy.Domain.Shared.Error.EasyException(ErrorCodes.Internal.ApiError, response.Error));
    //                    }
    //                }
    //                catch
    //                {
    //                    // no need to further processing is being stored 
    //                }
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            this.logger.LogError(ex.ToString());
    //        }

    //        response.Headers = result.Headers;

    //        return response;
    //    }
    //}
}
