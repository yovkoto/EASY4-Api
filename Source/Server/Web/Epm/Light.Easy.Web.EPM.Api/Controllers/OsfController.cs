namespace Light.Easy.Web.EPM.Api.Controllers
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Collections.Generic;
    using Light.Easy.Domain.Data;
    using Light.Easy.Web.EPM.Abstractions;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Services.Mapping;

    [Route("[controller]")]
    public class OsfController : EasyBaseController
    {
        private readonly ILogger<OsfController> logger;

        private readonly IOsfService osfService;

        public OsfController(ILogger<OsfController> logger,
            IOsfService osfService) //: base(brandService)
        {
            this.logger = logger;
            this.osfService = osfService;
        }

        [HttpGet]
        [Route("propertymap")]
        public ActionResult<IEnumerable<OsfPropertyMap>> GetOsfPropertyMaps()
            => this.Ok(this.osfService.GetPropertyMaps());

        [HttpPost]
        [Route("{action}")]
        public async Task<IActionResult> Create(OsfPropertyMapDTO model)
        {
            var osfProp = MappingProfile.MapperInstance.Map<OsfPropertyMap>(model);
            await this.osfService.Add(osfProp);

            return Ok();
        }


        [HttpPut]
        [Route("{action}")]
        public async Task<IActionResult> Update(OsfPropertyMapDTO model)
        {
            await this.osfService.Update(MappingProfile.MapperInstance.Map<OsfPropertyMap>(model));

            return Ok();
        }

        [HttpDelete]
        [Route("{action}/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await this.osfService.RemoveByKey(id);

            return Ok();
        }
    }
}
