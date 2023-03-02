namespace Light.Easy.Web.Cron.Api.Controllers
{
    using Light.Easy.Cron.BusinessLogic.Abstractions;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [Route("api/[controller]")]
    [ApiController]
    public class ImportController : ControllerBase
    {
        private readonly ICronService service;
      
        public ImportController(ICronService cronService)
        {
            this.service = cronService;
        }

        /// <summary>
        /// /Import/Eva TODO: implement
        /// </summary>
        /// <returns></returns>
        [HttpGet("[action]")]
        public async Task<IActionResult> Eva()
        {
            var res = await this.service.StartEVAimport(Request.Headers["Authorization"]);


            return Ok("done");
        }

        /// <summary>
        /// /Import/Nba TODO: implement
        /// </summary>
        /// <returns></returns>
        [HttpGet("[action]")]
        public IActionResult Nba()
        {
            return Ok("done");
        }
    }
}
