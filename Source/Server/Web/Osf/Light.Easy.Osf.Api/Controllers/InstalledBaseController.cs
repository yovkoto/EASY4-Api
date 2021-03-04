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
        private const string Search = "Search";

        private readonly IInstalledBaseService service;

        public InstalledBaseController(IInstalledBaseService service)
        {
            this.service = service;
        }

        [HttpGet]
        public async Task<object> Get([FromQuery] InstalledBaseRequestModel model)
            => await this.service.GetCustomer(model);
    }
}
