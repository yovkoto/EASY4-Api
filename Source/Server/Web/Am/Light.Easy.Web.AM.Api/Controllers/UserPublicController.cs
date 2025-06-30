namespace Light.Easy.Web.AM.Api.Controllers
{
    using Light.Easy.Domain.Common;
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
    using static Light.Easy.Domain.Common.Constants;

    [Route("user/pub/[action]")]
    [AllowAnonymous]
    public class UserPublicController : EasyBaseController
    {
        private readonly ILogger<UserController> logger;
        private readonly IUserService userService;
        private readonly IUserTanService userTanService;

        public UserPublicController(
            ILogger<UserController> logger,
            IUserService userService,
            IUserTanService userTanService)
            : base()
        {
            this.logger = logger;
            this.userService = userService;
            this.userTanService = userTanService;
        }

        /// <summary>
        /// Will change the status of an user.
        /// 2023-03.23 sm -> used in e3 FraudManager to block the user. Should be disabled after transfer of the FraudManager to E4
        /// </summary>
        /// <param name="username"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPatch]
        [Route("{username}/{status}")]
        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        public async Task<IActionResult> Status(string username, int status)
        {
            return await EasyWrapper<UserStatusDTO>.RunAutoAsync<UserStatusDTO, object>(
                async () =>
            {
                this.logger.LogInformation($"Attempting to set status: {username} = {status}");

                var u = await this.userService.PatchStatus(username, status);

                this.logger.LogInformation($"Successfully set status: {username} = {status}");

                return u;
            },
                null, null);
        }

        [HttpPost]
        [Route("password")]
        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        public async Task<IActionResult> Validate([FromBody] UserChangePasswordRequest model)
        {
            return await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, object>(
                async () =>
                {
                    return BaseWrapperResponse.NoContent();
                },
                null,
                null);
        }

        [HttpGet]
        [Route("{pw}")]
        [Authorize(Roles = Roles.PortalAdministrator)]
        public IActionResult GetHash(string pw)
        {
            return this.Ok(new { password = pw, hash = PasswordManager.CreateHash(pw) });
        }
    }
}
