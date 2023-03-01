namespace Light.Easy.Web.Cron.Api.Controllers
{
    using Microsoft.AspNetCore.Mvc;

    [Route("api/[controller]")]
    [ApiController]
    public class ImportController : ControllerBase
    {
        public ImportController()
        {

        }

        /// <summary>
        /// /Import/Eva TODO: implement
        /// </summary>
        /// <returns></returns>
        [HttpGet("[action]")]
        public IActionResult Eva()
        {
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
