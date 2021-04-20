namespace Light.Easy.Brand.BusinessLogic
{
    using System;
    using System.Linq;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Web.Log.Domain;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    public class BrandApiService : IBrandApiService
    {
        private readonly IBus bus;
        private readonly ILogger<BrandApiService> logger;

        public BrandApiService(IBus bus, ILogger<BrandApiService> logger)
        {
            if (bus == null)
            {
                bus = Bus.Factory.CreateUsingRabbitMq(rmq =>
                {
                    rmq.Host("localhost", host =>
                    {
                        host.Username("guest");
                        host.Password("guest");
                    });
                });
            }

            this.logger = logger;

            this.bus = bus;
        }

        public IApiResponse<D> Run<T, D>(IApiRequest request)
            where T : IApiResponse<D>, new()
            where D : new()
        {
            var log = new LogWebRequest();

            var netRequest = this.PrepareRequest(request);

            var nr = NetHelper.Run(netRequest);

            if(this.logger != null)
                this.logger.LogInformation("net: " + netRequest.Url);

            var response = this.Process<T, D>(nr, request);

            //todo: wrap smarter
            log.url = nr.Request.Url;
            log.operationId = request.operation.id;
            log.parentId = request.operation.parentId;
            log.container = ContainerContext.Current.Configuration.AppKey;
            log.username = request.operation.principal?.Identity.Name;
            log.responseHeaders = response.GetHeaders();
            log.requestHeaders = request.GetHeaders();
            log.request = request.model == null ? null : JsonConvert.SerializeObject(request.model);
            log.response = nr.Raw; // we log here the raw response from the api
            log.ended = DateTime.Now;
            log.httpCode = (int)nr.StatusCode;
            log.method = request.method.ToString();

            if (response.error != null && response.error.detail != null)
            {
                log.detailCode = response.error.detail.code;
            }

            this.bus.Publish<LogWebRequest>(log, x =>
            {
                if (request.operation.principal != null)
                {
                    x.Headers.Set(Constants.Security.Token, EasyPrincipal.GetToken(request.operation.principal));
                }
            });

            return response;
        }

        private NetRequest PrepareRequest(IApiRequest request)
        {
            var brandApi = ContainerContext.Current.Configuration
                .Local.Interfaces.Where(x => x.Id == InterfaceKeys.ApiBrand).First();

            var nr = new NetRequest()
            {
                Url = NetPath.Combine(brandApi.Url, request.url),
                Data = request.model,
                Method = request.method,
                Headers = request.headers,
                Credentials = string.IsNullOrEmpty(brandApi.Username) ? null : new NetCredentials()
                {
                    Username = brandApi.Username,
                    Password = brandApi.Password
                }
            };

            return nr;
        }

        private IApiResponse<D> Process<T, D>(NetResult result, IApiRequest request)
            where T : IApiResponse<D>, new()
            where D : new()
        {
            var response = new T();

            try
            {
                if (request.successCodes.ToList().Contains((int)result.StatusCode))
                {
                    response = JsonConvert.DeserializeObject<T>(result.Raw);

                    response.ok = true;
                    //todo : solve smarter
                    if (response.data == null)
                    {
                        response.data = JsonConvert.DeserializeObject<D>(result.Raw);
                    }

                    if (response is IApiAfterApply)
                    {
                        ((IApiAfterApply)response).ApplyAfter(request);
                    }

                    if (response.data != null && response.data is IEasyCompatible)
                    {
                        ((IEasyCompatible)response.data).compatibility = request.operation.compatibility;
                    }
                }
                else
                {
                    //todo: handle smarter ... details is object or string
                    try
                    {
                        response.error = JsonConvert.DeserializeObject<ApiError>(result.Raw);

                        if (response.data == null)
                        {
                            response.data = new D();

                            ((IContainsError)response.data)
                                .AppendError(new Easy.Domain.Shared.Error.EasyException(ErrorCodes.Internal.ApiError, response.error));
                        }
                    }
                    catch
                    {
                        // no need to further processing is being stored 
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }

            response.headers = result.Headers;

            return response;
        }
    }
}
