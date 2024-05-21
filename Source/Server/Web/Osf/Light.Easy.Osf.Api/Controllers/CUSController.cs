namespace Light.Easy.Osf.Api.Controllers
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.CUS;
    using Microsoft.AspNetCore.Authentication.JwtBearer;
    using Microsoft.AspNetCore.Mvc;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    [Route("[controller]")]
    public class CUSController : EasyBaseController
    {
        private readonly IOsfCustomerService customerService;

        public CUSController(IOsfCustomerService osfCustomerService)
        {
            this.customerService = osfCustomerService;
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> LoadCUSData([FromBody] CUSData data)
        {
            var res = await this.customerService.LoadCUS(data);

            return this.Ok(res);
        }
    }
}
