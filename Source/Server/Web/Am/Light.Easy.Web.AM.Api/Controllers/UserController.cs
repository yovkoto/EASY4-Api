namespace Light.Easy.Web.AM.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Utils.Password.Policy;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Threading.Tasks;

    [Route("[controller]/[action]")]
    [Authorize]
    public class UserController : EasyBaseController
    {
        private readonly ILogger<UserController> logger;
        private readonly IUserService userService;
        private readonly IUserTanService userTanService;

        public UserController(ILogger<UserController> logger,
            IUserService userService,
            IUserTanService userTanService)
        {
            this.logger = logger;
            this.userService = userService;
            this.userTanService = userTanService;
        }

        [HttpPost]
        [AllowAnonymous]
        [Security(SecurityRuleIp.Rules.Local, ESecurityType.valdiateIp)]
        public async Task<IActionResult> Login([FromBody] UserRequest model)
        {
            return await EasyWrapper<UserDTO>.RunAutoAsync<UserDTO, object>(async () =>
            {
                return await this.userService.Login(model);
            },
            null, null);
        }

        [HttpPost]
        [AllowAnonymous]
        [Security(SecurityRuleIp.Rules.Local, ESecurityType.valdiateIp)]
        public async Task<IActionResult> LoginAs([FromBody] UserRequest model)
        {
            return await EasyWrapper<UserDTO>.RunAutoAsync<UserDTO, object>(async () =>
            {
                return await this.userService.Login(model);
            },
            null, null);
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword([FromBody] UserChangePasswordRequest model)
        {
            var policy = PasswordPolicies.User;
            policy.AdditionalValidatonAsync = async password => !await this.userService.PasswordIsRepeated(password);
            policy.AdditionalValidationError = EPasswordPolicyError.IsRepetition;

            if (!policy.PasswordIsValid(model.PasswordNew, out EPasswordPolicyError error))
            {
                return BadRequest("Password does not match the requirements");
            }

            var currentUser = this.User as EasyPrincipal;
            var task = currentUser.IsInRole(Roles.PortalAdministrator)
                ? this.userService.ChangePassword(model)
                : this.userService.ChangeOwnPassword(model);

            return await EasyWrapper<UserDTO>.RunAutoAsync<UserDTO, object>(async () =>
            {
                return await task;
            },
            null, null);
        }

        [HttpPost]
        [Authorize(Roles = Roles.PortalAdministrator)]
        [Security(SecurityRuleIp.Rules.Local, ESecurityType.valdiateIp)]
        public async Task<IActionResult> CreateTan([FromBody] TanDTO model)
        {
            return await EasyWrapper<TanDTO>.RunAutoAsync<TanDTO, object>(async () =>
            {
                return await this.userTanService.CreateTan(model);
            },
            null, null);
        }

        [HttpPost]
        [Authorize(Roles = Roles.PortalAdministrator)]
        public async Task<IActionResult> ValidateTan([FromBody] TanDTO model)
        {
            return await EasyWrapper<TanDTO>.RunAutoAsync<TanDTO, object>(async () =>
            {
                return await this.userTanService.ValidateTan(model);
            },
            null, null);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = Roles.PortalAdministrator)]
        public async Task<IActionResult> Get(Guid id)
        {
            return await EasyWrapper<UserDTO>.RunAutoAsync<UserDTO, object>(async () =>
            {
                return await this.userService.GetByKey(id);
            },
            null, null);
        }

        [HttpGet]
        [Authorize(Roles = Roles.PortalAdministrator)]
        public async Task<IActionResult> Get()
        {
            var users = await this.userService.Get();
            return Ok(users);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Add([FromBody] UserDTO model)
        {
            var currentUser = this.User as EasyPrincipal;
            if (!this.userService.IsAllowedToAddAccounts(currentUser, model.Void))
            {
                return Forbid();
            }

            return await EasyWrapper<UserDTO>.RunAutoAsync<UserDTO, object>(async () =>
            {
                return await this.userService.Add(model);
            },
            null, null);
        }

        [HttpPut]
        [Authorize(Roles = Roles.PortalAdministrator)]
        public async Task<IActionResult> Update([FromBody] UserDTO model)
        {
            await this.userService.Update(model);
            return Ok();
        }

        [HttpDelete]
        [Authorize(Roles = Roles.PortalAdministrator)]
        public async Task<IActionResult> Delete([FromBody] UserDTO model)
        {
            await this.userService.Remove(model);
            return Ok();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = Roles.PortalAdministrator)]
        public async Task<IActionResult> Delete(Guid id)
        {
            await this.userService.RemoveByKey(id);
            return Ok();
        }
    }
}
