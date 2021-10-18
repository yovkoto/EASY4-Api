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

    internal class SessionService : ISessionService
    {
        private readonly OsfSettings settings;
        private readonly ICache cache;
        private readonly HttpClient client;
        public SessionService(
            IOptionsMonitor<OsfSettings> settings,
            ICache cache,
            HttpClient client)
        {
            this.settings = settings.CurrentValue ?? throw new ArgumentNullException(nameof(settings));
            this.cache = cache;
            this.client = client;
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

        public async Task<ResponseCacheModel> SetSession(string id)
        {
            //var client = this.clientFactory.CreateClient(nameof(SessionService));
            var res = NetHelper.Run(new NetRequest()
            {
                Method = HttpMethod.Post,
                Url = this.settings.Session.Url,
                Headers = this.settings.Session.Headers,
                ContentType = Constants.HttpContentType.ApplicationFormUrlEncoded,
                Data = this.settings.Session.Data,
            });

            if (res.Response == default)
            {
                return default;
            }

            var responseObj = JsonConvert.DeserializeObject<ResponseCacheModel>(res.Raw);

            await this.cache.SetObjectAsync(id, responseObj);

            return responseObj;
        }
    }
}
