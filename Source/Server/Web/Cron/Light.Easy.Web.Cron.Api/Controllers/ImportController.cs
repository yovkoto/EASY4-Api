namespace Light.Easy.Web.Cron.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Cron.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    [Route("[controller]")]
    [ApiController]
    public class ImportController : ControllerBase
    {
        private readonly ICronService service;
        private readonly ILogger<ImportController> logger;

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
            return this.Ok();
        }

        /// <summary>
        /// /Import/Nba TODO: implement
        /// </summary>
        /// <returns></returns>
        [HttpGet("[action]")]
        public IActionResult Nba()
        {
            return this.Ok("I am version 1 that will be used for rollback to");
        }

        [HttpGet("[action]")]
        public IActionResult Dealers()
        {
            this.service.ResetDealers();
            return this.Ok("Reset Dealers Cache");
        }
    }
}
