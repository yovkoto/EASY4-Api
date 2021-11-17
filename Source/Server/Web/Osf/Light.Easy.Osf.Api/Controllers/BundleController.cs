namespace Light.Easy.Osf.Api.Controllers
{
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.BundleModels;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Microsoft.AspNetCore.Mvc;
    using System.ServiceModel;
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
        public async Task<IActionResult> Eligibility([FromQuery] BundleRequestModel headerModel, [FromBody] BundleEligibilityRequestModel bodyModel)
        {
            var res = await this.service.GetBundleEligibility(headerModel, bodyModel, PathSeparator + GetBundleEligibilityUrl.ToLower());
            if (res.Error != null)
            {
                return StatusCode(res.Error.Status, res.Error.Detail.Text);
            }
            return Ok(res.Data);
        }

        [HttpPost(GetBundleEligibilityGigakombiUrl)] // /bundle/eligibility/gigakombi
        public async Task<IActionResult> Gigakombi([FromQuery] BundleRequestModel headerModel, [FromBody] BundleEligibilityRequestModel bodyModel)
        {
            var res = await this.service.GetBundleEligibility(headerModel, bodyModel, PathSeparator + GetBundleEligibilityGigakombiUrl.ToLower());
            if (res.Error != null)
            {
                return StatusCode(res.Error.Status, res.Error.Detail.Text);
            }
            return Ok(res.Data);
        }

        [HttpPost(GetBundleEligibilityGigakombiTvUrl)] // /bundle/eligibility/gigakombitv
        public async Task<IActionResult> Gigakombitv([FromQuery] BundleRequestModel headerModel, [FromBody] BundleEligibilityRequestModel bodyModel)
        {
            var res = await this.service.GetBundleEligibility(headerModel, bodyModel, PathSeparator + GetBundleEligibilityGigakombiTvUrl.ToLower());
            if (res.Error != null)
            {
                return StatusCode(res.Error.Status, res.Error.Detail.Text);
            }
            return Ok(res.Data);
        }

        [HttpPost(GetBundleEligibilityGigaCubeUrl)] // /bundle/eligibility/gigacube
        public async Task<IActionResult> Gigacube([FromQuery] BundleRequestModel headerModel, [FromBody] BundleEligibilityRequestModel bodyModel)
        {
            var res = await this.service.GetBundleEligibility(headerModel, bodyModel, PathSeparator + GetBundleEligibilityGigaCubeUrl.ToLower());
            if (res.Error != null)
            {
                return StatusCode(res.Error.Status, res.Error.Detail.Text);
            }
            return Ok(res.Data);
        }

        [HttpPost]
        public async Task<IActionResult> GigaCombi([FromBody] BundleGigaKombiModel model) {
            /* Todo: SH
                 1. customerSearch/installedBase to get partyId and address
                    a. if in cache get it, if not cache it: osf:dealer:customer#50857158:msisdn
                 2. BundleGigaKombiModel -> BundleEligibilityRequestModel
                    a. in the Tree object we have a property OsfKey
                        - if set, then use this value
                        - if not try to find over EPM - product/hardware/option
                        -> cartItemSkus
            */

            return null;
        }
    }
}
