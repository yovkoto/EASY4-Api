namespace Light.Easy.Osf.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Text.Json;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.AspNetCore.Http;
    using Newtonsoft.Json;

    internal class HttpHelperService : IHttpHelperService
    {
        private readonly ISessionService service;
        private readonly HttpClient client;
        private readonly IHttpContextAccessor httpContextAccessor;

        public HttpHelperService(ISessionService service, HttpClient client, IHttpContextAccessor httpContextAccessor)
        {
            this.service = service;
            this.client = client;
            this.httpContextAccessor = httpContextAccessor;
        }

        public async Task<ApiResponse> MakeRequest<T>(IOsfRequestModel model, APIsSettings settings, string sharedUrl, dynamic data)
        {
            var uid = $"{Easy.Domain.Common.Enums.EContainerNames.Osf}:{Easy.Domain.Common.Enums.ECashType.awsAuthToken}";
            var token = await this.service.FindSession(uid);

            settings.Headers[Constants.HttpHeaders.Authorization] = token.ToString();

            var res = await NetHelper.RunClientAsync(new NetRequest
            {
                Method = (data == null ? System.Net.Http.HttpMethod.Get : System.Net.Http.HttpMethod.Post),
                Url = $"{settings.Url}{sharedUrl}{this.GenerateQueryParameters(model)}",
                Headers = settings.Headers,
                Data = data,
            }, client);

            return Process<T>(res, this.httpContextAccessor);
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
                            .Select(x => $"{x.Key}={x.Value}"))}";
        }

        private ApiResponse Process<T>(NetResult result, IHttpContextAccessor httpContextAccessor)
        {
            var response = new ApiResponse();

            if (result.StatusCode == System.Net.HttpStatusCode.OK)
            {
                response.Ok = true;
                response.Data = result.Response switch
                {
                    null => JsonConvert.DeserializeObject(result.Raw),
                    _ => JsonConvert.DeserializeObject<T>(result.Raw)
                };
            }
            else if (result.StatusCode != System.Net.HttpStatusCode.OK)
            {
                try
                {
                    string responseError = nameof(responseError);
                    response.Error = new ApiError()
                    {

                        Detail = new ApiErrorDetail
                        {
                            Text = result.Raw
                        },
                        Status = Convert.ToInt32(result.StatusCode)
                    };
                    httpContextAccessor.HttpContext.Items.Add(responseError, response.Error.Detail.Text);
                   // HttpHelper.AddItem(responseError, response.Error.Detail.Text);
                }
                catch
                {
                    throw;
                }
            }
            return response;
        }
    }

    //public static class HttpHelper
    //{
    //    private static IHttpContextAccessor _accessor;
    //    public static void Configure(IHttpContextAccessor httpContextAccessor)
    //    {
    //        _accessor = httpContextAccessor;
    //    }

    //    public static HttpContext HttpContext => _accessor.HttpContext;
    //    public static void AddItem(object key, object value) => HttpContext.Items.Add(key, value);
    //}
}
