namespace Light.Easy.Osf.Api.Controllers
{
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Common.Filters;
    using Light.Easy.Osf.Domain.InstalledBaseModels;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [Route("")] // start routing from actions name not from controller name
    public class InstalledBaseController : ApiController
    {
        private const string Search = nameof(Search);
        private const string InstalledBase = nameof(InstalledBase);
        private const string Legacy = nameof(Legacy);
        private const string Mobile = nameof(Mobile);

        private const string GetInstalledBase = InstalledBase;
        private const string GetSearchInstalledBase = Search + PathSeparator + InstalledBase;
        private const string GetSearchLegacyMobileInstalledBase = Legacy + PathSeparator + Mobile + PathSeparator + GetSearchInstalledBase;

        private readonly IInstalledBaseService service;

        public InstalledBaseController(IInstalledBaseService service)
        {
            this.service = service;
        }

        [HttpGet(GetInstalledBase)] // /installedbase
        [ValidateModel]
        public async Task<IActionResult> Get([FromQuery] InstalledBaseRequestModel model)
        {
            var res = await this.service.GetCustomersInstalledBase(model, PathSeparator + GetInstalledBase.ToLower());
            if (res.Error != null)
            {
                return this.StatusCode(res.Error.Status, res.Error.Detail.Text);
            }

            return this.Ok(res.Data);
        }

        [HttpGet(GetSearchInstalledBase)] // /search/installedbase
        [ValidateModel]
        public async Task<IActionResult> GetSearch([FromQuery] InstalledBaseSearchRequestModel model)
        {
            var res = await this.service.GetCustomerInstalledBaseSearch(model, PathSeparator + GetSearchInstalledBase.ToLower());
            if (res.Error != null)
            {
                return this.StatusCode(res.Error.Status, res.Error.Detail.Text);
            }

            return this.Ok(res.Data);
        }

        [HttpGet(GetSearchLegacyMobileInstalledBase)] // legacy/mobile/search/installedbase
        [ValidateModel]
        public async Task<IActionResult> GetSearchLegacyMobile([FromQuery] InstalledBaseSearchRequestModel model)
        {
            var res = await this.service.GetCustomerInstalledBaseSearch(model, PathSeparator + GetSearchLegacyMobileInstalledBase.ToLower());
            if (res.Error != null)
            {
                return this.StatusCode(res.Error.Status, res.Error.Detail.Text);
            }

            return this.Ok(res.Data);
        }
    }
}
