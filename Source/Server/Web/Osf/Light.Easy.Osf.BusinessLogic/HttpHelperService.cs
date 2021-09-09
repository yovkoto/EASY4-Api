namespace Light.Easy.Osf.BusinessLogic
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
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

        public async Task<object> MakeRequest<T>(IOsfRequestModel model, APIsSettings settings, string sharedUrl)
        {
            var uid = $"{Easy.Domain.Common.Enums.EContainerNames.osf}:{Easy.Domain.Common.Enums.ECashType.awsAuthToken}";
            var token = await this.service.FindSession(uid);

            settings.Headers[Constants.HttpHeaders.Authorization] = token.ToString();

            var res = NetHelper.Run(new NetRequest
            {
                Url = $"{settings.Url}{sharedUrl}{this.GenerateQueryParameters(model)}",
                Headers = settings.Headers,
            });

            return res.Response switch
            {
                null => JsonConvert.DeserializeObject(res.Raw),
                _ => JsonConvert.DeserializeObject<T>(res.Raw)
            };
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
    }
}
