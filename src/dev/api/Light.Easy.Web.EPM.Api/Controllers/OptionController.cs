namespace Light.Easy.Web.EPM.Api.Controllers
{
    using Light.Easy.Core.Web.Mvc;
    using Light.Easy.Models.DTO.Store;
    using Light.Easy.Store.DataAccess.Abstractions;
    using Light.Easy.Store.Domain;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;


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
            return this.Ok(this.Mapper.ProjectTo<OptionDTO>(await this.optionService.All()).ToList());
        }
    }
}
