namespace Light.Easy.Web.EPM.Api.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;

    [Route("[controller]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class HardwareController : ReadController<Hardware, string>
    {
        private readonly IHardwareService hardwareService;

        public HardwareController(IHardwareService hardwareService)
            : base(hardwareService)
        {
            this.hardwareService = hardwareService;
        }

        [HttpGet("list")]
        public async Task<IActionResult> List()
        {
            var data = await this.hardwareService.Get();
            var mappedData = data.Select(kv => MappingProfile.MapperInstance.Map<HardwareGroupedByKeyAndBrand>(kv));
            return this.Ok(mappedData);
        }

        [HttpPost]
        public async Task<IActionResult> Create(HardwareDTO model)
        {
            var hardware = MappingProfile.MapperInstance.Map<Hardware>(model);

            hardware = await this.hardwareService.Add(hardware);

            return this.StatusCode(StatusCodes.Status201Created, hardware.Id);
        }

        [HttpPut]
        public async Task<IActionResult> Update(HardwareDTO model)
        {
            await this.hardwareService.Update(MappingProfile.MapperInstance.Map<Hardware>(model));

            return this.Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await this.hardwareService.RemoveByKey(id);

            return this.Ok();
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> Cached(string id) => this.Ok(await this.hardwareService.GetCached(id));
    }
}
