namespace Light.Easy.Web.Cron.Api.Controllers
{
    using Light.Easy.Cron.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [Route("[controller]")]
    [ApiController]
    public class ImportController : ControllerBase
    {
        private readonly ICronService service;

        public ImportController(ICronService cronService)
        {
            this.service = cronService;
        }

        /// <summary>
        /// /Import/Eva 
        /// </summary>
        /// <returns></returns>
        [HttpGet("[action]")]
        public async Task<IActionResult> Eva()
        {
            var res = await this.service.StartEVAimport(ContainerContext.Current.Configuration.EVAinfo.Token);
            return Ok();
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

        [HttpGet("[action]")]
        public IActionResult Dealers()
        {
            service.ResetDealers();
            return Ok("Reset Dealers Cache");
        }
    }
}
