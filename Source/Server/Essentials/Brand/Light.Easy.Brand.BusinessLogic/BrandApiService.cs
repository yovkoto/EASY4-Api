namespace Light.Easy.Brand.BusinessLogic
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Web.Log.Domain;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;
    using System.Net.Http;
    using System.IO;
    using System.Net.Http.Headers;
    using System.Net;
    using System.Security.Cryptography.X509Certificates;
    using System.Net.Security;
    using Light.Easy.Domain.Data.DTO.Base;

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

        public async Task<IApiResponse<D>> RunAsync<T, D>(IApiRequest request)
            where T : IApiResponse<D>, new()
            where D : new()
        {
            var t = await Task.Run(() =>
            {
                return this.Run<T, D>(request);
            });

            return t;
        }

        public IApiResponse<D> Run<T, D>(IApiRequest request)
            where T : IApiResponse<D>, new()
            where D : new()
        {
            var log = new LogWebRequest();

            var netRequest = this.PrepareRequest(request);

            var nr = NetHelper.Run(netRequest);
            //var test  = JsonConvert.SerializeObject(netRequest.Data, new JsonSerializerSettings { Formatting = Newtonsoft.Json.Formatting.Indented });
            //var test = JsonConvert.DeserializeObject<BaseModel>(netRequest.Data, new JsonSerializerSettings { Formatting = Newtonsoft.Json.Formatting.Indented });

            if (this.logger != null)
                this.logger.LogInformation("net: " + netRequest.Url);

            var response = this.Process<T, D>(nr, request);

            //todo: wrap smarter
            log.Url = nr.Request.Url;
            log.OperationId = request.Operation.Id;
            log.ParentId = request.Operation.ParentId;
            log.Container = ContainerContext.Current.Configuration.AppKey;
            log.Username = request.Operation.Principal?.Identity.Name;
            log.ResponseHeaders = response.GetHeaders();
            log.RequestHeaders = request.GetHeaders();
            log.Request = request.Model == null ? null : JsonConvert.SerializeObject(request.Model);
            log.Response = nr.Raw; // we log here the raw response from the api
            log.Ended = DateTime.Now;
            log.HttpCode = (int)nr.StatusCode;
            log.Method = request.Method.ToString();

            if (response.Error != null && response.Error.Detail != null)
            {
                log.DetailCode = response.Error.Detail.Code;
            }

            this.bus.Publish<LogWebRequest>(log, x =>
            {
                if (request.Operation.Principal != null)
                {
                    x.Headers.Set(Constants.Security.Token, EasyPrincipal.GetToken(request.Operation.Principal));
                }
            });

            return response;
        }

        private NetRequest PrepareRequest(IApiRequest request)
        {
            var brandApi = ContainerContext.Current.Configuration
                .Local.Interfaces.Where(x => x.Id == InterfaceKeys.ApiBrand).First();

            string url = brandApi.Url;

            if (request.IsLegacy)
            {
                url = url.Replace("api/brands/otelo", "magma/integration/api/mw-api/otelo-easy");
            }

            var nr = new NetRequest()
            {
                Url = NetPath.Combine(url, request.Url),
                Data = request.Model,
                Method = request.Method,
                Headers = request.Headers,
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

            bool go = false;
            if (go)
            {
                result.StatusCode = System.Net.HttpStatusCode.NoContent;
                result.Raw = "";
            }

            try
            {
                if (request.SuccessCodes.ToList().Contains((int)result.StatusCode))
                {
                    if (result.StatusCode != System.Net.HttpStatusCode.NoContent)
                    {
                        response = JsonConvert.DeserializeObject<T>(result.Raw);
                    }

                    response.Ok = true;
                    response.Result = result;

                    //todo : solve smarter
                    if (response.Data == null)
                    {
                        // ins some cases the response for a api is not the same and is being worked in ApplyAfter
                        try
                        {
                            response.Data = JsonConvert.DeserializeObject<D>(result.Raw);
                        }
                        catch(Exception ex) {
                            System.Diagnostics.Trace.WriteLine(ex);
                        }
                    }

                    if (response is IApiAfterApply)
                    {
                        ((IApiAfterApply)response).ApplyAfter(request);
                    }

                    if (response.Data != null && response.Data is IEasyCompatible)
                    {
                        ((IEasyCompatible)response.Data).Compatibility = request.Operation.Compatibility;
                    }
                }
                else
                {
                    //todo: handle smarter ... details is object or string
                    try
                    {
                        response.Error = JsonConvert.DeserializeObject<ApiError>(result.Raw);

                        if (response.Data == null)
                        {
                            response.Data = new D();

                            ((IContainsError)response.Data)
                                .AppendError(new Easy.Domain.Shared.Error.EasyException(ErrorCodes.Internal.ApiError, response.Error));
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
                this.logger.LogError(ex.ToString());
            }

            response.Headers = result.Headers;

            return response;
        }


        public HttpResponseMessage RunHttpClient(IApiRequest request)
        {
            DownloadFile(request).Wait();
            HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
            string writeFile = System.IO.Path.Combine(Environment.CurrentDirectory, $"./Data/XXX.temp");
            FileStream fileStream = File.OpenRead(writeFile);
            response.Content = new StreamContent(fileStream);
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            return response;
        }
        public async Task DownloadFile(IApiRequest request)
        {
            var netRequest = this.PrepareRequest(request);
            var url = netRequest.Url;

            var handler = new HttpClientHandler();

            if (netRequest.TrustSsl)
            {
                handler = new HttpClientHandler()
                {
                    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                };
            }

            using (HttpClient client = new HttpClient(handler))
            {
                foreach (var h in netRequest.Headers)
                {
                    client.DefaultRequestHeaders.Add(h.Key, h.Value);
                }
                client.DefaultRequestHeaders.Add("User-Agent", "brandApiService");
                client.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue(netRequest.ContentType ?? Constants.HttpContentType.ApplicationJson));

                if (netRequest.TrustSsl)
                {
                    System.Net.ServicePointManager.ServerCertificateValidationCallback =
                       ((sender, certificate, chain, sslPolicyErrors) => true);
                }

                string writeFile = System.IO.Path.Combine(Environment.CurrentDirectory, $"./Data/XXX.temp");
                using (HttpResponseMessage httpResponse = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead))
                using (Stream readStream = await httpResponse.Content.ReadAsStreamAsync())
                {
                    using (Stream writeStream = File.Open(writeFile, FileMode.Create))
                    {
                        await readStream.CopyToAsync(writeStream);
                    }
                }

            }

        }
    }
}
