namespace Light.Easy.Osf.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.Settings;
    using Light.Easy.Web.Log.Domain;
    using MassTransit;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    // todo: (2024-08-31 sm) : sm => refactore this bullshit once and for all. 
    internal class HttpHelperService : IHttpHelperService
    {
        private readonly ISessionService service;
        private readonly HttpClient client;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly string uid;
        private readonly IBus bus;
        private readonly ILogger<HttpHelperService> logger;

        public HttpHelperService(
            ISessionService service,
            HttpClient client,
            IHttpContextAccessor httpContextAccessor,
            IBus bus,
            ILogger<HttpHelperService> logger)
        {
            this.bus = bus;
            this.service = service;
            this.client = client;
            this.httpContextAccessor = httpContextAccessor;
            this.logger = logger;
            this.uid = $"{Easy.Domain.Common.Enums.EContainerNames.osf}";
        }

        public async Task<ApiResponse> MakeRequest<T>(
            IOsfRequestModel model,
            APIsSettings settings,
            string sharedUrl,
            object data,
            Easy.Domain.Common.Enums.EOsfCasheType tokenType,
            bool appendQueryParametersFromModel = true,
            JsonSerializerSettings serializerSettings = null)
        {
            var uid = $"{this.uid}:{tokenType}";

            var token = await this.service.FindSession(uid);

            settings.Headers[HttpHeaders.Authorization] = token.ToString();

            settings.Headers[HttpHeaders.CorrelationId] = model.OperationId.ToString();

            var req = new NetRequest
            {
                Method = data == null ? HttpMethod.Get : HttpMethod.Post,
                Url = NetPath.Combine(settings.Url, sharedUrl),
                Headers = settings.Headers,
                Data = data,
                ReturnStream = typeof(T) == typeof(Stream),
            };

            this.logger.LogInformation("call: " + req.Url);

            if (serializerSettings != null)
            {
                req.SerializerSettings = serializerSettings;
            }

            if (appendQueryParametersFromModel && model != null && !model.SkipOsfProperties)
            {
                req.Url += this.GenerateQueryParameters(model);
            }

            var res = await NetHelper.RunClientAsync(req, this.client);

            var response = this.Process<T>(res, this.httpContextAccessor);

            // for low in database WeblogRequst table
            var log = new LogWebRequest();
            log.Url = res.Request.Url;
            log.OperationId = model.OperationId;
            log.ParentId = model.ParentOperationId;
            log.Container = ContainerContext.Current.Configuration.AppKey;
            log.Username = this.httpContextAccessor.HttpContext.User?.Identity?.Name;

            var urlsReturnFiles = new List<string> { "/catalog" };

            if (response.Data is Stream)
            {
                if (urlsReturnFiles.Contains(sharedUrl))
                {
                    log.Response = sharedUrl;
                }
                else
                {
                    StreamReader reader = new StreamReader(response.Data as Stream);
                    log.Response = reader.ReadToEnd();

                    // refill it
                    response.Data = new MemoryStream(System.Text.Encoding.ASCII.GetBytes(log.Response ?? string.Empty));
                }
            }
            else
            {
                log.Response = res.Raw;
            }

            // todo: (sm 2021-12-05) -> azure log file + reference in the log
            if (log.Response != null && log.Response.Length > 220000)
            {
                log.Response = log.Response.Substring(0, 220000); // "{\"length\": " + log.Response.Length + "}";
            }

            log.ResponseHeaders = response.GetHeaders();
            log.RequestHeaders = res.Request.GetHeaders();
            log.Request = JsonConvert.SerializeObject(model);
            log.Request += data == null ? string.Empty : $" Body:{JsonConvert.SerializeObject(data, Formatting.None)}";
            log.Ended = res.Ended;
            log.HttpCode = response.Error != null ? response.Error.Status : (int)res.StatusCode;
            log.Method = res.Request.Method.ToString();
            await this.bus.Publish<LogWebRequest>(log);
            return response;
        }

        private string GenerateQueryParameters(object model)
        {
            var json = JsonConvert.SerializeObject(model);
            var urlParameters = JsonConvert.DeserializeObject<IReadOnlyDictionary<string, string>>(json);

            var url = ParseUrl(urlParameters);

            return url;

            string ParseUrl(IReadOnlyDictionary<string, string> urlParameters)
                => @$"?{string
                        .Join('&', urlParameters
                            .Where(x => x.Key != default && x.Value != default)
                            .Select(x => $"{x.Key}={x.Value}"))}
";
        }

        private ApiResponse Process<T>(NetResult result, IHttpContextAccessor httpContextAccessor)
        {
            // 2024-08-31 sm: to avoid crashes we will preserve the Raw response always.
            var response = new ApiResponse()
            {
                Raw = result.Raw
            };

            if (result.StatusCode == System.Net.HttpStatusCode.OK)
            {
                response.Ok = true;

                if (typeof(T) == typeof(Stream))
                {
                    response.Data = result.Stream;
                }
                else
                {
                    response.Data = result.Response switch
                    {
                        null => JsonConvert.DeserializeObject(result.Raw),
                        _ => JsonConvert.DeserializeObject<T>(result.Raw)
                    };
                }
            }
            else
            {
                try
                {
                    string responseError = nameof(responseError);
                    string responseUrlStatus = nameof(responseUrlStatus);
                    string responseRequest = nameof(responseRequest);
                    response.Error = new ApiError()
                    {
                        Detail = new ApiErrorDetail
                        {
                            Text = result.Raw
                        },
                        Inner = result.Request, // Put this when all the contollers shows onliy text of erro -this is good to put in save not to give back to client
                        Status = Convert.ToInt32(result.StatusCode)
                    };

                    response.StatusCode = result.StatusCode;

                    response.Status = (WebExceptionStatus)(int)result.StatusCode;

                    if (!httpContextAccessor.HttpContext.Items.TryGetValue(responseError, out _))
                    {
                        httpContextAccessor.HttpContext.Items.Add(responseError, response.Error.Detail.Text);
                    }

                    if (!httpContextAccessor.HttpContext.Items.TryGetValue(responseUrlStatus, out _))
                    {
                        httpContextAccessor.HttpContext.Items.Add(responseUrlStatus, $"Url:{result.Request.Url} Status:{response.Error.Status}");
                    }

                    if (!httpContextAccessor.HttpContext.Items.TryGetValue(responseRequest, out _))
                    {
                        httpContextAccessor.HttpContext.Items.Add(responseRequest, $"Request Headers:{result.Request.GetHeaders()}");
                    }
                }
                catch
                {
                    throw;
                }
            }

            // reaise exceptions for apiError which must be written in logs and not be showen in client api response
            if (!response.Ok)
            {
                if (result.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    throw new EasyException(ErrorCodes.Container.Osf.OsfAuthorizeProblems);
                }
            }

            response.Headers = new Dictionary<string, string>();
            foreach (var h in result.ResponseClient.Headers)
            {
                for (int i = 0; i < h.Value.Count(); i++)
                {
                    response.Headers.Add(h.Key + i, h.Value.ElementAt(i));
                }
            }

            return response;
        }
    }
}
