namespace Light.Easy.Osf.BusinessLogic
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Common;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.Settings;
    using Newtonsoft.Json;

    internal class HttpHelperService : IHttpHelperService
    {
        private readonly ISessionService service;

        public HttpHelperService(ISessionService service)
        {
            this.service = service;
        }

        public async Task<ApiResponse> MakeRequest<T>(IOsfRequestModel model, APIsSettings settings, string sharedUrl, dynamic data)
        {
            var uid = $"{Easy.Domain.Common.Enums.EContainerNames.Osf}:{Easy.Domain.Common.Enums.ECashType.awsAuthToken}";
            var token = await this.service.FindSession(uid);

            settings.Headers[Constants.HttpHeaders.Authorization] = token.ToString();

            var res = NetHelper.Run(new NetRequest
            {
                Method = (data == null ? System.Net.Http.HttpMethod.Get : System.Net.Http.HttpMethod.Post),
                Url = $"{settings.Url}{sharedUrl}{this.GenerateQueryParameters(model)}",
                Headers = settings.Headers,
                Data = data,
            });

            return Process<T>(res);
            //return responseApi.Response switch
            //{
            //    null => JsonConvert.DeserializeObject(responseApi.Raw),
            //    _ => JsonConvert.DeserializeObject<T>(responseApi.Raw)
            //};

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

        private ApiResponse Process<T>(NetResult result)
        {
            var response = new ApiResponse();

            if (result.StatusCode == System.Net.HttpStatusCode.OK)
            {
                response.Ok = true;
                response.ActionResult = result.Response switch
                {
                    null => JsonConvert.DeserializeObject(result.Raw),
                    _ => JsonConvert.DeserializeObject<T>(result.Raw)
                };
            }
            else if (result.StatusCode != System.Net.HttpStatusCode.OK)
            {
                try
                {
                    var err = JsonConvert.DeserializeObject<OsfErrorRequestModel>(result.Raw);
                    err.code = err.code ?? ((int)result.StatusCode).ToString();
                    response.Error = err;
                }
                catch
                {
                }
            }
            return response;
        }
    }
}
