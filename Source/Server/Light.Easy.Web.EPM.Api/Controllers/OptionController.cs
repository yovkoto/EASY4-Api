namespace Light.Easy.Web.EPM.Api.Controllers
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Store.DataAccess.Abstractions;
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
            return this.Ok((await this.optionService.All()).To<OptionDTO>());
        }
    }
}
