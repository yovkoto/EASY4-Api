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
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.AspNetCore.Http;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    internal class HttpHelperService : IHttpHelperService
    {
        private readonly ISessionService service;
        private readonly HttpClient client;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly string uid;

        public HttpHelperService(ISessionService service, HttpClient client, IHttpContextAccessor httpContextAccessor)
        {
            this.service = service;
            this.client = client;
            this.httpContextAccessor = httpContextAccessor;
            this.uid = $"{Easy.Domain.Common.Enums.EContainerNames.Osf}:{Easy.Domain.Common.Enums.ECashType.awsAuthToken}";
        }

        public async Task<ApiResponse> MakeRequest<T>(IOsfRequestModel model, APIsSettings settings, string sharedUrl, dynamic data)
        {
            var token = await this.service.FindSession(this.uid);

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
                            Text = result.Raw
                        },
                        //Inner = result.Request, // Put this when all the contollers shows onliy text of erro -this is good to put in save not to give back to client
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
                if (result.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    //if there is Auth problem try to remove the cash from the last saved token
                    this.service.RemoveSession(this.uid).GetAwaiter();//.ConfigureAwait(false);
                    //var token = this.service.FindSession(uid).GetAwaiter();
                    //await MakeRequest<T>(model, settings.CustomerSearch, sharedUrl);
                    //result.Request.Headers[Constants.HttpHeaders.Authorization] = token.ToString();

                    //var res = NetHelper.RunClientAsync(result.Request, client).GetAwaiter();
                    throw new EasyException(ErrorCodes.Container.Osf.OsfAuthorizeProblems);
                }
            }
            return response;
        }
    }
}
