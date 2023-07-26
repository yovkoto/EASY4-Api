namespace Light.Easy.Osf.BusinessLogic
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.InstalledBaseModels;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.Extensions.Options;

    internal class InstalledBaseService : IInstalledBaseService
    {
        private readonly OsfSettings settings;
        private readonly IHttpHelperService httpHelperService;

        public InstalledBaseService(
            IOptionsMonitor<OsfSettings> settings,
            IHttpHelperService httpHelperService)
        {
            this.settings = settings.CurrentValue ?? throw new ArgumentNullException(nameof(settings));
            this.httpHelperService = httpHelperService;
        }

        public async Task<ApiResponse> GetCustomersInstalledBase(InstalledBaseRequestModel model, string sharedUrl)
            => await this.httpHelperService.MakeRequest<InstalledBaseResponseModel>(model, this.settings.InstalledBase, sharedUrl);

        public async Task<ApiResponse> GetCustomerInstalledBaseSearch(InstalledBaseSearchRequestModel model, string sharedUrl)
          => await this.httpHelperService.MakeRequest<InstalledBaseResponseModel>(model, this.settings.InstalledBase, sharedUrl);

    }
}
