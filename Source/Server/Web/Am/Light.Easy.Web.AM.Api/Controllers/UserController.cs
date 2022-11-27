namespace Light.Easy.Web.AM.Api.Controllers
{
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common;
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
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Web.Am.Domain.DTO;
    using Light.Easy.Domain.Shared.Utils.Password.Policy;

    [Route("[controller]/[action]")]
    [AllowAnonymous]
    public class UserController : EasyBaseController
    {
        private readonly EasyPrincipal currentUser;
        private readonly ILogger<UserController> logger;
        private readonly IUserService userService;
        private readonly IUserTanService userTanService;

        public UserController(ILogger<UserController> logger,
            IUserService userService,
            IUserTanService userTanService)
        {
            this.currentUser = this.User as EasyPrincipal;
            this.logger = logger;
            this.userService = userService;
            this.userTanService = userTanService;
        }

        [Security(SecurityRuleIp.Rules.Local, ESecurityType.valdiateIp)]
        public async Task<IActionResult> Login([FromBody] UserRequest model)
        {
            return await EasyWrapper<UserLoginDTO>.RunAutoAsync<UserLoginDTO, object>(async () =>
            {
                return await this.userService.Login(model);
            },
            null, null);
        }

        [HttpPost]
        [Authorize(Roles = Roles.AllAfterLogin)]
        public async Task<IActionResult> ChangePassword([FromBody] UserChangePasswordRequest model)
        {
            var policy = PasswordPolicies.User;

            if (!policy.PasswordIsValid(model.PasswordNew))
            {
                return BadRequest("Password does not match the requirements");
            }

            var task = this.currentUser.IsInRole(Roles.PortalAdministrator)
                ? this.userService.ChangePassword(model)
                : this.userService.ChangeOwnPassword(model);

            return await EasyWrapper<UserDTO>.RunAutoAsync<UserDTO, object>(async () =>
            {
                return await task;
            },
            null, null);
        }

        [Security(SecurityRuleIp.Rules.Local, ESecurityType.valdiateIp)]
        [HttpPost]
        public async Task<IActionResult> CreateTan([FromBody] TanDTO model)
        {
            return await EasyWrapper<TanDTO>.RunAutoAsync<TanDTO, object>(async () =>
            {
                return await this.userTanService.CreateTan(model);
            },
            null, null);
        }

        [HttpPost]
        public async Task<IActionResult> ValidateTan([FromBody] TanDTO model)
        {
            return await EasyWrapper<TanDTO>.RunAutoAsync<TanDTO, object>(async () =>
            {
                return await this.userTanService.ValidateTan(model);
            },
            null, null);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            return await EasyWrapper<UserDTO>.RunAutoAsync<UserDTO, object>(async () =>
            {
                return await this.userService.GetByKey(id);
            },
            null, null);
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return await EasyWrapper<List<UserDTO>>.RunAutoAsync<List<UserDTO>, object>(async () =>
            {
                return (await this.userService.Get()).ToList();
            },
            null, null);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Add([FromBody] UserDTO model)
        {
            if (!this.userService.IsAllowedToAddAccounts(this.currentUser, model.Void))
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
        public async Task<IActionResult> Update([FromBody] UserDTO model)
        {
            await this.userService.Update(model);
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromBody] UserDTO model)
        {
            await this.userService.Remove(model);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await this.userService.RemoveByKey(id);
            return Ok();
        }
    }
}
