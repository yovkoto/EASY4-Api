using Light.Easy.Brand.Abstractions;
using Light.Easy.Brand.Domain;
using Light.Easy.Domain.Common;
using Light.Easy.Domain.Common.Models;
using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Shared.Context;
using Light.Easy.Domain.Shared.Utils;
using Light.Easy.Web.Log.Abstractions;
using Light.Easy.Web.Log.Domain;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using static Light.Easy.Domain.Common.Constants;

namespace Light.Easy.Brand.BusinessLogic
{
    public class BrandApiService : IBrandApiService
    {
        IBus bus;

        public BrandApiService(IBus bus) {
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

                //var serviceCollection = new Microsoft.Extensions.DependencyInjection.ServiceCollection();
                //bus = (IBus) serviceCollection.Where(x => x.ServiceType == typeof(IBus)).FirstOrDefault();
            }

            this.bus = bus;
        }

        public IApiResponse<D> Run<T,D>(IApiRequest request) 
            where T : IApiResponse<D>, new()
        {
            LogWebRequest log = new LogWebRequest();

            var nr = NetHelper.Run(this.PrepareRequest(request));

            var response = this.Process<T, D>(nr, request);

            //todo: wrap smarter
            log.url = request.url;
            log.operationId = request.operation.id;
            log.container = ContainerContext.Current.Configuration.AppKey;
            log.username = request.operation.principal.Identity.Name;
            log.request = request.model == null ? null : JsonConvert.SerializeObject(request.model);
            log.response = response.ok ?
                response.data == null ? null : JsonConvert.SerializeObject(response.data)
                : (response.error == null ? nr.Raw : JsonConvert.SerializeObject(response.error));
            log.ended = DateTime.Now;
            log.httpCode = (int)nr.StatusCode;
            log.method = request.method.ToString();

            if (response.error != null && response.error.detail != null)
                log.detailCode = response.error.detail.code;
            //

            this.bus.Publish<LogWebRequest>(log);

            return response;
        }

        NetRequest PrepareRequest(IApiRequest request) {
            var brandApi = ContainerContext.Current.Configuration
                .Local.Interfaces.Where(x => x.id == ContainerContext.ApiBrand).First();

            NetRequest nr = new NetRequest() { 
                Url = NetPath.Combine(brandApi.url, request.url),
                Data = request.model,
                Method = request.method,
                Headers = request.headers,
                Credentials = string.IsNullOrEmpty(brandApi.username) ? null : new NetCredentials() { 
                    Username = brandApi.username,
                    Password = brandApi.password
                }
            };

            return nr;
        }

        IApiResponse<D> Process<T, D>(NetResult result, IApiRequest request) 
            where T : IApiResponse<D>, new()
        {
            T response = new T();

            if (request.successCodes.ToList().Contains((int)result.StatusCode))
            {
                response = JsonConvert.DeserializeObject<T>(result.Raw);
                response.ok = true;
                //todo : solve smarter
                if (response.data == null) { 
                    response.data = JsonConvert.DeserializeObject<D>(result.Raw);
                }
            }
            else {
                response.error = JsonConvert.DeserializeObject<ApiError>(result.Raw);
                    //new Easy.Domain.Shared.Error.EasyException(ErrorCodes.Internal.UnknownApiError);
            }

            return response;
        }
    }
}
