namespace Light.Easy.Osf.BusinessLogic
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.BundleModels;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.Extensions.Options;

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

        public async Task<ApiResponse> GetBundleEligibility(BundleRequestModel headerModel, BundleEligibilityRequestModel bodyModel, string sharedUrl)
        {
            var result = await this.httpHelperService.MakeRequest<BundleEligibilityResponseModel>(headerModel, this.settings.InstalledBase, sharedUrl, bodyModel);

            /* Todo: SH
                1. translate productOffering.id => easyKey
                    a. appies to all except cable
                    b. the value for easyKey is in (prod,hardware,option).osfKey
            */

            return result;
        }
    }
}
