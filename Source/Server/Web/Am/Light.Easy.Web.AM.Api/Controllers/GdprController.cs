namespace Light.Easy.Web.AM.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Web.AM.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = Policies.AlowedClientApps)]
    public class GdprController : Controller
    {
        private readonly IUserService userService;

        public GdprController(IUserService userService)
        {
            this.userService = userService;
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> Apply()
        {
            await this.userService.ApplyGdpr();
            return this.Ok();
        }

        [HttpGet("[action]")]
        public IActionResult Nba()
        {
            return this.Ok("I am version 1 used for rollback to");
        }
    }
}
