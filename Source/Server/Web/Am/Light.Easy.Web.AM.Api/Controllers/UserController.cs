namespace Light.Easy.Web.AM.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.Am.Domain.DTO;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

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

        // If no username is provided in the request we just create a new user using the info in UserInfo property
        // and auto-generated username and password (first login)

        // If username is provided we do not have to provide the UserInfo field and in this case we just search for the
        // user with the correct username and activate their account
        [HttpPost]
        [Authorize(Policy = "ActivateDeactivate")]
        public async Task<IActionResult> Activate([FromBody] UserActivationRequest model)
        {
            var currentUser = EasyPrincipal.FromContext(HttpContext);
            string _void = null;

            if (currentUser.IsInRole(Roles.ShopManager) || currentUser.IsInRole(Roles.UserManager))
            {
                _void = currentUser.VoId;
            }

            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(async () =>
            {
                await this.userService.ActivateUser(model, _void);
                return new VoidResponseDTO();
            }, null, null);
        }

        [HttpPost]
        [Authorize(Policy = "ActivateDeactivate")]
        public async Task<IActionResult> Deactivate([FromBody] UserDeactivationRequest model)
        {
            var currentUser = EasyPrincipal.FromContext(HttpContext);
            string _void = null;

            if (currentUser.IsInRole(Roles.ShopManager) || currentUser.IsInRole(Roles.UserManager))
            {
                _void = currentUser.VoId;
            }

            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(async () =>
            {
                await this.userService.DeactivateUser(model, _void);
                return new VoidResponseDTO();
            }, null, null);
        }

        [HttpPost]
        [AllowAnonymous]
        [Security(SecurityRuleIp.Rules.Local, ESecurityType.valdiateIp)]
        public async Task<IActionResult> Login([FromBody] UserRequest model)
        {
            return await EasyWrapper<UserLoginDTO>.RunAutoAsync<UserLoginDTO, object>(async () =>
            {
                var loginDto = await this.userService.Login(model);
                return loginDto;
            },
            null, null);
        }

        [HttpPost]
        [AllowAnonymous]
        [Security(SecurityRuleIp.Rules.Local, ESecurityType.valdiateIp)]
        public async Task<IActionResult> LoginAs([FromBody] SuperUserLoginRequest model)
        {
            return await EasyWrapper<UserDTO>.RunAutoAsync<UserDTO, object>(async () =>
            {
                var userDto = await this.userService.LoginAs(model.SessionId, model.Void);
                return userDto;
            },
            null, null);
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword([FromBody] UserChangePasswordRequest model)
        {
            var task = this.User.IsInRole(Roles.PortalAdministrator)
                ? this.userService.ChangePassword(model)
                : this.userService.ChangeOwnPassword(model);

            return await EasyWrapper<UserDTO>.RunAutoAsync<UserDTO, object>(async () =>
            {
                var userDto = await task;
                return userDto;
            },
            null, null);
        }

        [HttpPost]
        public async Task<IActionResult> ChangeStatus([FromBody] UserChangeStatusRequest model)
        {
            return await EasyWrapper<UserDTO>.RunAutoAsync<UserDTO, object>(async () =>
            {
                var userDto = await this.userService.ChangeStatus(model);
                return userDto;
            },
            null, null);
        }

        [HttpPost]
        [AllowAnonymous]
        [Security(SecurityRuleIp.Rules.Local, ESecurityType.valdiateIp)]
        public async Task<IActionResult> CreateTan([FromBody] TanDTO model)
        {
            return await EasyWrapper<TanDTO>.RunAutoAsync<TanDTO, object>(async () =>
            {
                var tanDto = await this.userTanService.CreateTan(model);
                return tanDto;
            },
            null, null);
        }

        [HttpPost]
        [Security(SecurityRuleIp.Rules.Local, ESecurityType.valdiateIp)]
        //[Authorize(Roles = Roles.PortalAdministrator)]
        public async Task<IActionResult> ValidateTan([FromBody] TanDTO model)
        {
            return await EasyWrapper<TanDTO>.RunAutoAsync<TanDTO, object>(async () =>
            {
                var tanDto = await this.userTanService.ValidateTan(model);
                return tanDto;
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

            return await EasyWrapper<UserDTO>.RunAutoAsync<UserDTO, object>(async () =>
            {
                if (!this.userService.IsAllowedToAddUser(EasyPrincipal.FromClaims(this.User), model.Void))
                {
                    this.logger.LogError($"User: {this.User.Identity.Name} is not allowed to create new users in {model.Void}");
                    throw new EasyException(ErrorCodes.Container.Am.AddUserForbidden);
                }

                var userDto = await this.userService.Add(model);
                return userDto;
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

        [HttpPatch]
        [Authorize(Roles = Roles.PortalAdministrator)]
        public async Task<IActionResult> Update([FromBody] UserPatchDTO model)
        {
            await this.userService.Patch(model);
            return Ok();
        }

        [HttpPatch]
        [Authorize(Roles = Roles.PortalAdministrator)]
        [Route("{username}/{status}")]
        public async Task<IActionResult> Status(string username, int status)
        {
            var u = await this.userService.PatchStatus(username, status);
            return Ok(u);
        }

        [HttpPost]
        [Authorize(Roles = Roles.PortalAdministrator)]
        [Route("{username}")]
        public async Task<IActionResult> ResetPassword(string username) => Ok(await this.userService.ResetPassword(username));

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
