namespace Light.Easy.Osf.BusinessLogic
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.SessionModels;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.Extensions.Caching.Distributed;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using System;
    using System.Net.Http;
    using System.Threading.Tasks;

    public class SessionService : ISessionService
    {
        private readonly OsfSettings settings;
        private readonly IDistributedCache cache;

        public SessionService(IOptions<OsfSettings> settings, IDistributedCache cache)
        {
            this.settings = settings.Value ?? throw new ArgumentNullException(nameof(settings));
            this.cache = cache;
        }

        public async Task<object> FindSession(RequestObj input)
        {
            var value = await this.cache.GetStringAsync(input.Id);

            if (value == null)
            {
                value = await this.SetSession(input);
            }

            return value;
        }

        public async Task<string> SetSession(RequestObj input)
        {
            var res = NetHelper.Run(new NetRequest()
            {
                Method = HttpMethod.Post,
                Url = this.settings.Settings.Url,
                Headers = this.settings.Settings.Headers,
                ContentType = Constants.HttpContentType.ApplicationFormUrlEncoded,
                Data = this.settings.Settings.Data,
            });

            if (res.Response == default)
            {
                return "Nope.";
            }

            var responseObj = JsonConvert.DeserializeObject<ResponseObj>(res.Raw);

            await this.cache.SetStringAsync(input.Id, responseObj.Token, new DistributedCacheEntryOptions
            {
                AbsoluteExpiration = DateTimeOffset.Now.AddMinutes(3),

                // AbsoluteExpiration = DateTimeOffset.Now.AddMinutes(t.Expires),
            });

            return responseObj.Token;
        }
    }
}
