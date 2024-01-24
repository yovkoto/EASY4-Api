namespace Light.Easy.Web.EPM.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.EPM.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [Route("[controller]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class BlacklistController : EasyBaseController
    {
        private readonly IBlacklistService blacklistService;

        public BlacklistController(IBlacklistService blacklistService)
        {
            this.blacklistService = blacklistService;
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetBlackListedResults()
        {
            var blacklisted = await this.blacklistService.Get();

            return this.Ok(blacklisted);
        }
    }
}
