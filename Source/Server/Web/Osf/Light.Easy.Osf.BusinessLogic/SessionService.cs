namespace Light.Easy.Osf.BusinessLogic
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.SessionModels;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;
    using static Light.Easy.Osf.Domain.Common.OsfConstants;

    /// <summary>
    /// todo: (sm 2024-02-03) discover - Maybe a class from SH which handles the asw token.
    /// </summary>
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
            string sessionUrl;
            dynamic sessionHeaders;
            if (id.Split(":")[1] == Easy.Domain.Common.Enums.EOsfCasheType.VodafoneAuthToken.ToString())
            {
                sessionUrl = this.settings.SessionVodafon.Url;
                sessionHeaders = this.settings.SessionVodafon.Headers ?? new Dictionary<string, string>();
            }
            else
            {
                sessionUrl = this.settings.Session.Url;
                sessionHeaders = this.settings.Session.Headers ?? new Dictionary<string, string>();
            }

            var res = await NetHelper.RunClientAsync(
                new NetRequest
                {
                    Method = HttpMethod.Post,
                    Url = sessionUrl,
                    Headers = sessionHeaders,
                    ContentType = Constants.HttpContentType.ApplicationFormUrlEncoded,
                    Data = this.settings.Session.Data,
                }, this.client);

            this.Process<ResponseCacheModel>(res, this.httpContextAccessor);
            var responseObj = JsonConvert.DeserializeObject<ResponseCacheModel>(res.Raw);

            var timespan = TimeSpan.FromSeconds(responseObj.Expires);
            var expInMinutes = (timespan.Hours * 60) + timespan.Minutes - RangeInMinutesBeforeTokenExpiration;
            await this.cache.SetObjectAsync(id, responseObj, expInMinutes);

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
                    httpContextAccessor.HttpContext.Items.Add(responseError, response.Error.Detail.Text);
                    httpContextAccessor.HttpContext.Items.Add(responseUrlStatus, $"Url:{result.Request.Url} Status:{response.Error.Status}");
                    httpContextAccessor.HttpContext.Items.Add(responseRequest, $"Request:{result.Request}");
                }
                catch
                {
                    throw;
                }
            }

            // reaise exceptions for apiError which must be written in logs and not be showen in client api response
            if (!response.Ok)
            {
                throw new EasyException(ErrorCodes.Container.Osf.OsfAuthorizeProblems);
            }

            return response;
        }
    }
}
