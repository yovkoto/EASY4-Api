namespace Light.Easy.Osf.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.InstalledBaseModels;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("api/[controller]")]
    public class InstalledBaseController : ControllerBase
    {
        private const string PathSeparator = "/";

        private const string Search = nameof(Search);
        private const string InstalledBase = nameof(InstalledBase);

        private const string GetInstalledBase = InstalledBase;
        private const string GetSearchInstalledBase = Search + PathSeparator + InstalledBase;

        private readonly IInstalledBaseService service;

        public InstalledBaseController(IInstalledBaseService service)
        {
            this.service = service;
        }

        [HttpGet]
        public async Task<object> Get([FromQuery] InstalledBaseRequestModel model)
            => await this.service.GetCustomers(model, PathSeparator + GetInstalledBase.ToLower());

        [HttpGet(Search)]
        public async Task<object> GetSearch([FromQuery] InstalledBaseRequestModel model)
        => await this.service.GetCustomers(model, PathSeparator + GetSearchInstalledBase.ToLower());
    }
}
