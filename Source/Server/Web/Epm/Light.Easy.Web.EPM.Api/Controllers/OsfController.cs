namespace Light.Easy.Web.EPM.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.EPM.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    [Route("[controller]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class OsfController : EasyBaseController
    {
        private readonly IOsfService osfService;

        public OsfController(IOsfService osfService) // : base(brandService)
        {
            this.osfService = osfService;
        }

        [HttpGet]
        [Route("propertymap")]
        public ActionResult<IEnumerable<OsfPropertyMap>> GetOsfPropertyMaps() => this.Ok(this.osfService.GetPropertyMaps());

        [HttpGet]
        [Route("optionmap")]
        public ActionResult<IEnumerable<ProductHardwareOption>> GetOptionMaps() => this.Ok(this.osfService.GetOptionMaps());

        [HttpPost]
        public async Task<IActionResult> Create(OsfPropertyMapDTO model)
        {
            var osfProp = MappingProfile.MapperInstance.Map<OsfPropertyMap>(model);
            osfProp = await this.osfService.Add(osfProp);

            return this.StatusCode(StatusCodes.Status201Created, osfProp.Id);
        }

        [HttpPut]
        public async Task<IActionResult> Update(OsfPropertyMapDTO model)
        {
            await this.osfService.Update(MappingProfile.MapperInstance.Map<OsfPropertyMap>(model));

            return this.Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await this.osfService.RemoveByKey(id);

            return this.Ok();
        }
    }
}
