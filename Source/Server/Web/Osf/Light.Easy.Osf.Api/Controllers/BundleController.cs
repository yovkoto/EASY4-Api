namespace Light.Easy.Osf.Api.Controllers
{
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.BundleModels;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [Route("")] //start routing from actions name not from controller name
    public class BundleController : ApiController
    {
        private const string Bundle = nameof(Bundle);
        private const string GetBundleEligibilityUrl = Bundle + PathSeparator + nameof(Eligibility);
        private const string GetBundleEligibilityGigakombiUrl = GetBundleEligibilityUrl + PathSeparator + nameof(Gigakombi);
        private const string GetBundleEligibilityGigakombiTvUrl = GetBundleEligibilityUrl + PathSeparator + nameof(Gigakombitv);
        private const string GetBundleEligibilityGigaCubeUrl = GetBundleEligibilityUrl + PathSeparator + nameof(Gigacube);

        private readonly IBundleService service;

        public BundleController(IBundleService service)
        {
            this.service = service;
        }

        [HttpPost(GetBundleEligibilityUrl)] // /bundle/eligibility 
        public async Task<object> Eligibility([FromQuery] BundleRequestModel headerModel, [FromBody] BundleEligibilityRequestModel bodyModel)
            => await this.service.GetBundleEligibility(headerModel, bodyModel, PathSeparator + GetBundleEligibilityUrl.ToLower());

        [HttpPost(GetBundleEligibilityGigakombiUrl)] // /bundle/eligibility/gigakombi
        public async Task<object> Gigakombi([FromQuery] BundleRequestModel headerModel, [FromBody] BundleEligibilityRequestModel bodyModel)
            => await this.service.GetBundleEligibility(headerModel, bodyModel, PathSeparator + GetBundleEligibilityGigakombiUrl.ToLower());

        [HttpPost(GetBundleEligibilityGigakombiTvUrl)] // /bundle/eligibility/gigakombitv
        public async Task<object> Gigakombitv([FromQuery] BundleRequestModel headerModel, [FromBody] BundleEligibilityRequestModel bodyModel)
          => await this.service.GetBundleEligibility(headerModel, bodyModel, PathSeparator + GetBundleEligibilityGigakombiTvUrl.ToLower());

        [HttpPost(GetBundleEligibilityGigaCubeUrl)] // /bundle/eligibility/gigacube
        public async Task<object> Gigacube([FromQuery] BundleRequestModel headerModel, [FromBody] BundleEligibilityRequestModel bodyModel)
         => await this.service.GetBundleEligibility(headerModel, bodyModel, PathSeparator + GetBundleEligibilityGigaCubeUrl.ToLower());

    }
}
