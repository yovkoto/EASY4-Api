namespace Light.Easy.Web.EPM.Api.Controllers
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Web.EPM.BusinessLogic;

    [Route("[controller]")]
    public class OsfController : EasyBaseController
    {
        private readonly ILogger<OsfController> logger;

        private readonly OsfService service;

        public OsfController(ILogger<OsfController> logger,
            OsfService service) //: base(brandService)
        {
            this.logger = logger;
            this.service = service;
        }

        [HttpGet]
        [Route("propertymap")]
        public async Task<ActionResult<IEnumerable<BrandDTO>>> GetOsfPropertyMaps()
        {
            return this.Ok(this.service.GetPropertyMaps());
        }
    }
}
