namespace Light.Easy.Osf.BusinessLogic
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.InstalledBaseModels;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;

    internal class InstalledBaseService : IInstalledBaseService
    {
        private readonly OsfSettings settings;
        private readonly ISessionService service;
        private readonly IHttpHelperService httpHelperService;

        public InstalledBaseService(
            IOptions<OsfSettings> settings,
            ISessionService service,
            IHttpHelperService httpHelperService)
        {
            this.settings = settings.Value ?? throw new ArgumentNullException(nameof(settings));
            this.service = service;
            this.httpHelperService = httpHelperService;
        }

        public async Task<object> GetCustomer(InstalledBaseRequestModel model)
        {
            var token = await this.service.FindSession(model.Id);

            this.settings.InstalledBase.Headers[Constants.HttpHeaders.Authorization] = token.ToString();

            var url = $"{this.settings.InstalledBase.Url}{await this.httpHelperService.GenerateQueryParameters(model)}";

            var res = NetHelper.Run(new NetRequest
            {
                Url = url,
                Headers = this.settings.InstalledBase.Headers,
            });

            return res.Response switch
            {
                null => JsonConvert.DeserializeObject(res.Raw),
                _ => JsonConvert.DeserializeObject<InstalledBaseResponseModel>(res.Raw)
            };
        }
    }
}
