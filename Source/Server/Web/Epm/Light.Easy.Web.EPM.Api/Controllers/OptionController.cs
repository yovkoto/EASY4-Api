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
    using MassTransit.Initializers;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    [Route("[controller]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class OptionController : ReadController<Option, string>
    {
        private readonly ILogger<OptionController> logger;
        private readonly IOptionService optionService;

        public OptionController(IOptionService optionService, ILogger<OptionController> logger)
            : base(optionService)
        {
            this.logger = logger;
            this.optionService = optionService;
        }

        [HttpGet("[action]")]
        public async Task<ActionResult<IEnumerable<OptionDTO>>> List() =>
            this.Ok(await this.optionService.Get().Select(x => MappingProfile.MapperInstance.Map<IEnumerable<OptionsGroupedByBrand>>(x)));

        [HttpPost]
        public async Task<IActionResult> Create(OptionDTO model)
        {
            var option = MappingProfile.MapperInstance.Map<Option>(model);
            option = await this.optionService.Add(option);

            return this.StatusCode(StatusCodes.Status201Created, option.Id);
        }

        [HttpPut]
        public async Task<IActionResult> Update(OptionDTO model)
        {
            await this.optionService.Update(MappingProfile.MapperInstance.Map<Option>(model));

            return this.Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await this.optionService.RemoveByKey(id);

            return this.Ok();
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> Cached(string id) => this.Ok(await this.optionService.GetCached(id));
    }
}
