namespace Light.Easy.Web.EPM.Api.Controllers
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using System.Linq;

    [Route("[controller]")]
    public class OptionController : ReadController<Option, int>
    {
        private readonly ILogger<OptionController> logger;
        private readonly IOptionService optionService;

        public OptionController(
            IOptionService optionService,
            ILogger<OptionController> logger) : base(optionService)
        {
            this.logger = logger;
            this.optionService = optionService;
        }

        [HttpGet("list")]
        public async Task<ActionResult<IEnumerable<OptionDTO>>> List()
        {
            this.logger.LogInformation("log list");
            return this.Ok((await this.optionService.Get()).ToList().Select(x => MappingProfile.MapperInstance.Map<OptionDTO>(x)));
        }

        [HttpPost]
        [Route("{action}")]
        public async Task<IActionResult> Create(OptionDTO model)
        {
            var option = MappingProfile.MapperInstance.Map<Option>(model);
            await this.optionService.Add(option);

            return Ok();
        }


        [HttpPut]
        [Route("{action}")]
        public async Task<IActionResult> Update(OptionDTO model)
        {
            await this.optionService.Update(MappingProfile.MapperInstance.Map<Option>(model));

            return Ok();
        }

        [HttpDelete]
        [Route("{action}/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await this.optionService.RemoveByKey(id);

            return Ok();
        }
    }
}
