namespace Light.Easy.Osf.BusinessLogic
{
    using System;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.SessionModels;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    internal class SessionService : ISessionService
    {
        private readonly OsfSettings settings;
        private readonly ICache cache;
        private readonly HttpClient client;
        private readonly IHttpContextAccessor httpContextAccessor;

        public SessionService(
            IOptionsMonitor<OsfSettings> settings,
            ICache cache,
            HttpClient client,
            IHttpContextAccessor httpContextAccessor)
        {
            this.settings = settings.CurrentValue ?? throw new ArgumentNullException(nameof(settings));
            this.cache = cache;
            this.client = client;
            this.httpContextAccessor = httpContextAccessor;
        }

        public async Task<ResponseCacheModel> FindSession(string id)
        {
            var value = await this.cache.GetObjectAsync<ResponseCacheModel>(id);

            return value switch
            {
                null => await this.SetSession(id),
                _ => value
            };
        }
        public async Task RemoveSession(string id)
        {
            await this.cache.RemoveAsync(id);
        }

        public async Task<ResponseCacheModel> SetSession(string id)
        {
            var res = await NetHelper.RunClientAsync(new NetRequest
            {
                Method = HttpMethod.Post,
                Url = this.settings.Session.Url,
                Headers = this.settings.Session.Headers,
                ContentType = Constants.HttpContentType.ApplicationFormUrlEncoded,
                Data = this.settings.Session.Data,
            }, client);

            Process<ResponseCacheModel>(res, this.httpContextAccessor);
            //var res = NetHelper.Run(new NetRequest()
            //{
            //    Method = HttpMethod.Post,
            //    Url = this.settings.Session.Url,
            //    Headers = this.settings.Session.Headers,
            //    ContentType = Constants.HttpContentType.ApplicationFormUrlEncoded,
            //    Data = this.settings.Session.Data,
            //});

            //if (res.Response == default)
            //{
            //    return default;
            //}
            //if (!response.Ok)//write the real problems in middleware from api call and throw the exception 500
            //{
            //    throw new EasyException(ErrorCodes.Container.Osf.OsfCacheProblem);
            //}

            var responseObj = JsonConvert.DeserializeObject<ResponseCacheModel>(res.Raw);

            await this.cache.SetObjectAsync(id, responseObj);

            return responseObj;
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
            else
            {
                try
                {
                    string responseError = nameof(responseError);
                    string responseRequest = nameof(responseRequest);
                    response.Error = new ApiError()
                    {

                        Detail = new ApiErrorDetail
                        {
                            Text = result.Raw,
                        },
                        Inner = result.Request,
                        Status = Convert.ToInt32(result.StatusCode)
                    };
                    httpContextAccessor.HttpContext.Items.Add(responseError, response.Error.Detail.Text);
                    httpContextAccessor.HttpContext.Items.Add(responseRequest, $"Url:{result.Request.Url} Status:{response.Error.Status}");
                }
                catch
                {
                    throw;
                }
            }
            //reaise exceptions for apiError which must be written in logs and not be showen in client api response
            if (!response.Ok)
            {
                //if (result.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                //{
                //    throw new EasyException(ErrorCodes.Container.Osf.OsfAuthorizeProblems);
                //    //throw new EasyException(ErrorCodes.Container.Osf.OsfCacheProblem);
                //}
                //common for this url is Authrization
                throw new EasyException(ErrorCodes.Container.Osf.OsfAuthorizeProblems);
            }
            return response;
        }
    }
}
