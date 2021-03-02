namespace Light.Easy.Osf.BusinessLogic
{
    using System;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.SessionModels;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;

    public class SessionService : ISessionService
    {
        private readonly OsfSettings settings;
        private readonly ICache cache;

        public SessionService(IOptions<OsfSettings> settings, ICache cache)
        {
            this.settings = settings.Value ?? throw new ArgumentNullException(nameof(settings));
            this.cache = cache;
        }

        public async Task<ResponseObj> FindSession(RequestObj input)
        {
            var value = await this.cache.GetObject<ResponseObj>(input.Id);

            if (value == null)
            {
                value = await this.SetSession(input);
            }

            return value;
        }

        public async Task<ResponseObj> SetSession(RequestObj input)
        {
            var res = NetHelper.Run(new NetRequest()
            {
                Method = HttpMethod.Post,
                Url = this.settings.Settings.Url,
                Headers = this.settings.Settings.Headers,
                ContentType = Constants.HttpContentType.ApplicationFormUrlEncoded,
                Data = this.settings.Settings.Data,
            });

            ResponseObj response = new ResponseObj
            {
                Expires = 1,
                Token = "token",
                TokenType = "type"
            };
            await this.cache.SetObject(input.Id, response,response.Expires);

            if (res.Response == default)
            {
                return default;
            }


            var responseObj = JsonConvert.DeserializeObject<ResponseObj>(res.Raw);

            await this.cache.SetObject(input.Id, responseObj);

            return responseObj;
        }
    }
}
