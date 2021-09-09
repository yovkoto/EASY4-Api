namespace Light.Easy.Osf.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.InstalledBaseModels;
    using Microsoft.AspNetCore.Mvc;

    [Route("")] //start routing from actions name not from controller name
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
        public async Task<object> Get([FromQuery] InstalledBaseRequestModel model)
            => await this.service.GetCustomersInstalledBase(model, PathSeparator + GetInstalledBase.ToLower());

        [HttpGet(GetSearchInstalledBase)] // /search/installedbase
        public async Task<object> GetSearch([FromQuery] InstalledBaseSearchRequestModel model)
            => await this.service.GetCustomerInstalledBaseSearch(model, PathSeparator + GetSearchInstalledBase.ToLower());

        [HttpGet(GetSearchLegacyMobileInstalledBase)] // legacy/mobile/search/installedbase
        public async Task<object> GetSearchLegacyMobile([FromQuery] InstalledBaseSearchRequestModel model)
        => await this.service.GetCustomerInstalledBaseSearch(model, PathSeparator + GetSearchLegacyMobileInstalledBase.ToLower());
    }
}
