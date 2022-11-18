namespace Light.Easy.Web.AM.Api.Controllers
{
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    [Route("[controller]")]
    public class UserController : EasyBaseController
    {
        private readonly ILogger<UserController> logger;
        private readonly IUserService userService;

        public UserController(ILogger<UserController> logger, IUserService userService)
        {
            this.logger = logger;
            this.userService = userService;
        }

        [AllowAnonymous]
        [HttpPost("[action]")]
        public async Task<IActionResult> Login([FromBody] UserRequest model)
        {
            return await EasyWrapper<UserDTO>.RunAuto<UserDTO, object>(() =>
            {
                return this.userService.Login(model).Result;
            },
            null, null);
        }

        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        [HttpPost("[action]")]
        public async Task<IActionResult> ChangePassword([FromBody] UserChangePasswordRequest model)
        {
            return await EasyWrapper<UserDTO>.RunAuto<UserDTO, object>(() =>
            {
                return this.userService.Login(model).Result;
            },
            null, null);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> CreateTan([FromBody] TanDTO model)
        {
            return await EasyWrapper<UserDTO>.RunAuto<UserDTO, object>(() =>
            {
                return null;
            },
            null, null);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> ValidateTan([FromBody] TanDTO model)
        {
            return await EasyWrapper<UserDTO>.RunAuto<UserDTO, object>(() =>
            {
                return null;
            },
            null, null);
        }
    }
}
