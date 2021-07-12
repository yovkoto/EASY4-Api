namespace Light.Easy.Web.EPM.Api.Controllers
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    [Route("[controller]")]
    public class HardwareController : ReadController<Hardware, int>
    {
        private readonly ILogger<HardwareController> logger;
        private readonly IHardwareService hardwareService;

        public HardwareController(
            IHardwareService hardwareService,
            ILogger<HardwareController> logger) : base(hardwareService)
        {
            this.logger = logger;
            this.hardwareService = hardwareService;
        }

        [HttpPost]
        [Route("{action}")]
        public async Task<IActionResult> Create(HardwareDTO model)
        {
            var hardware = MappingProfile.MapperInstance.Map<Hardware>(model);
            await this.hardwareService.Add(hardware);

            return Ok();
        }


        [HttpPut]
        [Route("{action}")]
        public async Task<IActionResult> Update(HardwareDTO model)
        {
            await this.hardwareService.Update(MappingProfile.MapperInstance.Map<Hardware>(model));

            return Ok();
        }

        [HttpDelete]
        [Route("{action}/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await this.hardwareService.RemoveByKey(id);

            return Ok();
        }
    }
}
