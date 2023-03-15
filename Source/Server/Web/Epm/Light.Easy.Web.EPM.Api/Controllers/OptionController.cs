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
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Authorization;
    using Light.Easy.Domain.Common;

    [Route("[controller]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class OptionController : ReadController<Option, string>
    {
        private readonly ILogger<OptionController> logger;
        private readonly IOptionService optionService;

        public OptionController(IOptionService optionService, ILogger<OptionController> logger) : base(optionService)
        {
            this.logger = logger;
            this.optionService = optionService;
        }

        [HttpGet("[action]")]
        public async Task<ActionResult<IEnumerable<OptionDTO>>> List()
            => this.Ok((await this.optionService.Get()).Select(x => MappingProfile.MapperInstance.Map<OptionDTO>(x)));

        [HttpPost]
        public async Task<IActionResult> Create(OptionDTO model)
        {
            var option = MappingProfile.MapperInstance.Map<Option>(model);
            option = await this.optionService.Add(option);

            return StatusCode(StatusCodes.Status201Created, option.Id);
        }

        [HttpPut]
        public async Task<IActionResult> Update(OptionDTO model)
        {
            await this.optionService.Update(MappingProfile.MapperInstance.Map<Option>(model));

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await this.optionService.RemoveByKey(id);

            return Ok();
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> Cached(string id) => Ok(await this.optionService.GetCached(id));
    }
}
