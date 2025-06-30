namespace Light.Easy.Web.AM.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Web.AM.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [ApiController]
    [Route("[controller]/[action]")]
    [Authorize(Policy = Policies.AlowedClientApps)]
    public class MaskUserController : Controller
    {
        private readonly IUserService userService;

        public MaskUserController(IUserService userService)
        {
            this.userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> MaskInformation()
        {
            return await EasyWrapper<object>.RunAutoAsync<object, object>(
                async () =>
                {
                    await this.userService.MaskInformationForOldUsers();
                    return this.Ok();
                },
                null, null);
        }
    }
}
