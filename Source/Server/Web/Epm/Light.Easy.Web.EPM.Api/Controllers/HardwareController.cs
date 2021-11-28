namespace Light.Easy.Web.EPM.Api.Controllers
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [Route("[controller]")]
    public class HardwareController : ReadController<Hardware, string>
    {
        private readonly IHardwareService hardwareService;

        public HardwareController(IHardwareService hardwareService) : base(hardwareService)
        {
            this.hardwareService = hardwareService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(HardwareDTO model)
        {
            var hardware = MappingProfile.MapperInstance.Map<Hardware>(model);
            hardware = await this.hardwareService.Add(hardware);

            return StatusCode(StatusCodes.Status201Created, hardware.Id);
        }


        [HttpPut]
        public async Task<IActionResult> Update(HardwareDTO model)
        {
            await this.hardwareService.Update(MappingProfile.MapperInstance.Map<Hardware>(model));

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await this.hardwareService.RemoveByKey(id);

            return Ok();
        }
    }
}
