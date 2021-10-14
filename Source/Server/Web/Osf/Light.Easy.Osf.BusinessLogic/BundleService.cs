namespace Light.Easy.Osf.BusinessLogic
{
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.BundleModels;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.Extensions.Options;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;

    public class BundleService : IBundleService
    {
        private readonly OsfSettings settings;
        private readonly IHttpHelperService httpHelperService;

        public BundleService(
            IOptionsMonitor<OsfSettings> settings,
            IHttpHelperService httpHelperService)
        {
            this.settings = settings.CurrentValue ?? throw new ArgumentNullException(nameof(settings));
            this.httpHelperService = httpHelperService;
        }

        public async Task<object> GetBundleEligibility(BundleRequestModel headerModel, BundleEligibilityRequestModel bodyModel, string sharedUrl)
            => await this.httpHelperService.MakeRequest<BundleEligibilityResponseModel>(headerModel, settings.InstalledBase, sharedUrl, bodyModel);



    }
}
