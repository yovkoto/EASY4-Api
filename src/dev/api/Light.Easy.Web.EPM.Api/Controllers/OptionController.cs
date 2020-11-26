using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Light.Easy.Core.Web.Mvc;
using Light.Easy.Models.DTO.Store;
using Light.Easy.Store.DataAccess.Abstractions;
using Light.Easy.Store.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Light.Easy.Web.EPM.Api.Controllers
{
    [ApiController]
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
        public async Task<ActionResult<IEnumerable<OptionDTO>>> List() {
            return this.Ok(this.Mapper.ProjectTo<OptionDTO>(await this.optionService.All()).ToList());
        }
    }
}
