namespace Light.Easy.Cron.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Light.Easy.Cron.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Microsoft.AspNetCore.Http;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    public class HttpHelperCronService : IHttpHelperCronService
    {
        private readonly HttpClient client;
        private readonly IHttpContextAccessor httpContextAccessor;

        public HttpHelperCronService(HttpClient client, IHttpContextAccessor httpContextAccessor)
        {
            this.client = client;
            this.httpContextAccessor = httpContextAccessor;
        }

        public async Task<ApiResponse> MakeRequest<T>(string url, Dictionary<string, string> headers, string token, string data)
        {
            headers[HttpHeaders.Authorization] = token;

            // headers[HttpHeaders.CorrelationId] = model.operationId.ToString();
            var res = await NetHelper.RunClientAsync(
                new NetRequest
                {
                    Method = data == null ? HttpMethod.Get : HttpMethod.Post,
                    Url = url,
                    Headers = headers,
                    Data = data,
                    ReturnStream = typeof(T) == typeof(Stream),
                }, this.client);

            var response = this.Process<T>(res, this.httpContextAccessor);

            return response;
        }

        private ApiResponse Process<T>(NetResult result, IHttpContextAccessor httpContextAccessor)
        {
            var response = new ApiResponse();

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
