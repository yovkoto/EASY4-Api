namespace Light.Easy.Osf.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.CUS;
    using Microsoft.AspNetCore.Mvc;

    [Route("[controller]")]
    public class CUSController : EasyBaseController
    {
        private readonly IOsfCustomerService customerService;

        public CUSController(IOsfCustomerService osfCustomerService)
        {
            this.customerService = osfCustomerService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> LoadCUSData([FromBody] CUSData data)
        {
            return this.Ok(await this.customerService.LoadCUS(data));
        }
    }
}
