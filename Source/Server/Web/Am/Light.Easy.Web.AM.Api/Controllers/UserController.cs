namespace Light.Easy.Web.AM.Api.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.Am.Domain.DTO;
    using Light.Easy.Web.AM.Domain.DTO;
    using Light.Easy.Web.AM.Domain.Filter;
    using Light.Easy.Web.AM.Domain.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;
    using Microsoft.Extensions.Hosting;
    using static System.Runtime.InteropServices.JavaScript.JSType;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Domain.Common.Extensions;

    // Actions in this controller are ordered by their HTTP method
    [Route("[controller]/[action]")]
    //[Authorize(Policy = Policies.Authenticated)]
    public class UserController : EasyBaseController
    {
        private readonly ILogger<UserController> logger;
        private readonly IUserService userService;
        private readonly IUserTanService userTanService;
        private readonly IElearningService elearningService;
        private readonly IWebHostEnvironment env;
        private readonly IAccountService accountService;

        public UserController(
            ILogger<UserController> logger,
            IUserService userService,
            IUserTanService userTanService,
            IElearningService elearningService,
            IWebHostEnvironment env,
            IAccountService accountService)
            : base()
        {
            this.logger = logger;
            this.userService = userService;
            this.userTanService = userTanService;
            this.elearningService = elearningService;
            this.env = env;
            this.accountService = accountService;
        }

        // If no username is provided in the request we just create a new user using the info in UserInfo property
        // and auto-generated username and password (first login)

        // If username is provided we do not have to provide the UserInfo field and in this case we just search for the
        // user with the correct username and activate their account
        [HttpPost]
        [Authorize(Policy = Policies.ActivateDeactivate)]
        public async Task<IActionResult> Activate([FromBody] UserActivationRequest model)
        {
            var currentUser = EasyPrincipal.FromContext(this.HttpContext);

            string _void = null;

            if (currentUser.IsInRole(Roles.ShopManager) || currentUser.IsInRole(Roles.UserManager))
            {
                _void = currentUser.VoId;
            }

            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
                async () =>
            {
                this.logger.LogInformation($"Attempting to activate user: {model.Username}");
                await this.userService.ActivateUser(model, _void);
                this.logger.LogInformation($"Successfully activated user: {model.Username}");
                return new VoidResponseDTO();
            }, null, null);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="EasyException"></exception>
        [HttpPost]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.Positions.Vb, Roles.Positions.Vl)]
        public async Task<IActionResult> Add([FromBody] UserDTO model)
        {
            return await EasyWrapper<UserDTO>.RunAutoAsync<UserDTO, object>(
                async () =>
            {
                var currentUser = EasyPrincipal.FromContext(this.HttpContext);

                if (currentUser.IsDealer && !this.userService.IsAllowedToAddUser(EasyPrincipal.FromClaims(this.User), model.Void))
                {
                    this.logger.LogError($"User: {this.User.Identity.Name} is not allowed to create new users in {model.Void}");

                    throw new EasyException(ErrorCodes.Container.Am.AddUserForbidden);
                }

                // 2023-04-09 sm - disabled
                // if(!model.AutoActivate.HasValue)
                //    model.AutoActivate = true;
                var userDto = await this.userService.Add(model);

                this.logger.LogInformation($"Successfully added user: {model.Username}");

                return userDto;
            },
                null, null);
        }

        [HttpPost]
        [AuthorizeRoles(Roles.PortalAdministrator)]
        public async Task<IActionResult> AddRange([FromBody] IEnumerable<UserDTO> models)
        {
            return await EasyWrapper<EasyList<UserDTO>>.RunAutoAsync<EasyList<UserDTO>, object>(
                async () =>
                {
                    EasyPrincipal currentUser = EasyPrincipal.FromContext(this.HttpContext);

                    List<UserDTO> addedUsers = new List<UserDTO>();
                    EasyList<UserDTO> users = new EasyList<UserDTO>();

                    foreach (UserDTO user in models)
                    {
                        if (currentUser.IsDealer && !this.userService.IsAllowedToAddUser(EasyPrincipal.FromClaims(this.User), user.Void))
                        {
                            this.logger.LogError($"User: {this.User.Identity.Name} is not allowed to create new users in {user.Void}");
                            throw new EasyException(ErrorCodes.Container.Am.AddUserForbidden);
                        }

                        UserDTO userDto = await this.userService.Add(user);
                        addedUsers.Add(userDto);

                        this.logger.LogInformation($"Successfully added user: {user.Username}");

                        UserActivationRequest activationRequest = this.MapToUserActivationRequest(userDto);
                        await this.Activate(activationRequest);
                    }

                    users.Data = addedUsers;

                    return users;
                },
                null, null);
        }

        private UserActivationRequest MapToUserActivationRequest(UserDTO userDTO)
        {
            return new UserActivationRequest
            {
                Id = userDTO.Id,
                Username = userDTO.Username,
                Void = userDTO.Void,
            };
        }

        /// <summary>
        /// 2024-07-03 sm: This endpoint is used to load a userdata from the am in BO.
        /// </summary>
        /// <param name="id">Guid id of an user.</param>
        /// <returns><see cref="UserLoginDTO"/>.</returns>
        [HttpGet("{id}")]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.Temo.Dealer, Roles.Temo.BackOffice, Roles.Positions.Vb, Roles.Positions.Vl, Roles.Positions.Hl, Roles.Positions.Bo)]
        public async Task<IActionResult> Am(string id)
        {
            return await EasyWrapper<UserLoginDTO>.RunAutoAsync<UserLoginDTO, object>(
                async () =>
            {
                this.logger.LogInformation($"Getting information for user with id: {id}");
                Guid userId = Guid.Empty;

                UserLoginDTO res = null;

                if (Guid.TryParse(id, out userId))
                {
                    res = MappingProfile.MapperInstance.Map<UserLoginDTO>(await this.userService.GetByKey(id));
                }
                else
                {
                    res = MappingProfile.MapperInstance.Map<UserLoginDTO>(await this.userService.GetByUsername(id));
                }

                if (res.TypeId == (int)EUserType.dealer)
                {
                    await this.userService.AppendDealer(res);
                }

                return res;
            },
                null, null);
        }

        [HttpPatch]
        [Authorize(Roles = Roles.PortalAdministrator)]
        [Route("~/[controller]/{username}/apply")]
        public async Task<IActionResult> Apply(string username, [FromBody] PropertyMapperModel model)
        {
            return await EasyWrapper<UserDTO>.RunAutoAsync<UserDTO, object>(
                async () =>
            {
                model.Id = username;
                return await this.userService.ApplyProperties(model);
            },
                null, null);
        }

        [HttpPost]
        public async Task<IActionResult> ChangeStatus([FromBody] UserChangeStatusRequest model)
        {
            return await EasyWrapper<UserDTO>.RunAutoAsync<UserDTO, object>(
                async () =>
            {
                var userDto = await this.userService.ChangeStatus(model);
                this.logger.LogInformation($"User: {model.Username} successfully changed their status to a new one with id: {model.StatusId}");
                return userDto;
            },
                null, null);
        }

        [HttpPost]
        [AllowAnonymous]
        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        public async Task<IActionResult> CreateTan([FromBody] TanDTO model)
        {
            return await EasyWrapper<TanDTO>.RunAutoAsync<TanDTO, object>(
                async () =>
            {
                var tanDto = await this.userTanService.CreateTan(model);

                this.logger.LogInformation($"Tan for user: {model.Username} created successfully");

                return tanDto;
            },
                null, null);
        }

        [HttpPost]
        [Authorize(Policy = Policies.Authenticated)]
        public async Task<IActionResult> CreateTanCus([FromBody] TanDTO model)
        {
            if (model.ValidUntil != null)
            {
                // g.p. Convert to german time because there is a mismatch in timezones
                TimeZoneInfo germanTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central European Standard Time");
                model.ValidUntil = TimeZoneInfo.ConvertTime(model.ValidUntil.Value, germanTimeZone);
            }

            return await EasyWrapper<TanDTO>.RunAutoAsync<TanDTO, object>(
                async () =>
                {
                    var tanDto = await this.userTanService.CreateTan(model);

                    this.logger.LogInformation($"Tan for user: {model.Username} created successfully");

                    return tanDto;
                },
                null, null);
        }

        [HttpPost]
        [Authorize(Policy = Policies.ActivateDeactivate)]
        public async Task<IActionResult> Deactivate([FromBody] UserDeactivationRequest model)
        {
            var currentUser = EasyPrincipal.FromContext(this.HttpContext);
            string _void = null;

            if (currentUser.IsInRole(Roles.ShopManager) || currentUser.IsInRole(Roles.UserManager))
            {
                _void = currentUser.VoId;
            }

            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
                async () =>
            {
                this.logger.LogInformation($"Attempting to deactivate user: {model.Username}");
                await this.userService.DeactivateUser(model, _void);
                this.logger.LogInformation($"Successfully deactivated user: {model.Username}");
                return new VoidResponseDTO();
            }, null, null);
        }

        [HttpDelete]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.ShopManager, Roles.UserManager)]
        public async Task<IActionResult> Delete([FromBody] UserDTO model)
        {
            this.logger.LogInformation($"Attempting to delete user: {model.Username}");
            await this.userService.Remove(model);
            this.logger.LogInformation($"User: {model.Username} deleted successfully");
            return this.Ok();
        }

        [HttpDelete("~/[controller]/{username}/delete")]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.ShopManager, Roles.UserManager)]
        public async Task<IActionResult> Delete(string username)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
                async () =>
            {
                if (Guid.TryParse(username, out Guid userId))
                {
                    await this.userService.RemoveByKey(userId);
                }
                else
                {
                    await this.userService.RemoveByUsername(username);
                }

                return new VoidResponseDTO();
            }, null, null);
        }

        [HttpDelete("~/[controller]/{username}/deletesoft")]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.ShopManager, Roles.UserManager)]
        public async Task<IActionResult> DeleteSoft(string username)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
                async () =>
                {
                    await this.userService.RemoveSoftByUsername(username);

                    return new VoidResponseDTO();
                }, null, null);
        }

        [HttpGet]
        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        [AllowAnonymous]
        [Route("~/[controller]/{username}/[action]")]
        public async Task<IActionResult> Exists(string username) => this.Ok(await this.userService.Exists(username));

        [HttpPost]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.Temo.Dealer, Roles.Temo.BackOffice, Roles.Positions.Vb, Roles.Positions.Vl, Roles.Positions.Bo, Roles.Positions.Hl)]
        public async Task<IActionResult> Filter(UserFilterCriteria model)
        {
            return await EasyWrapper<object>.RunAutoAsync<object, object>(
                async () =>
            {
                return await this.userService.Filter(this.User, model);
            },
                null, null);
        }

        [HttpPost("~/[controller]/v2/filter")]
        [AuthorizeRoles(Roles.E3User, Roles.PortalAdministrator, Roles.Positions.Vb, Roles.Positions.Vl, Roles.Positions.Bo, Roles.Positions.Hl)]
        public async Task<IActionResult> FilterV2(UserFilterCriteria model)
        {
            return await EasyWrapper<LinqFilterResponse>.RunAutoAsync<LinqFilterResponse, object>(
                async () =>
            {
                return await this.userService.LinqFilter(this.User, model);
            },
                null, null);
        }

        [HttpGet("{id}")]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.UserManager, Roles.ShopManager, Roles.Temo.BackOffice)]
        public async Task<IActionResult> Get(string id)
        {
            return await EasyWrapper<UserRequestResponse>.RunAutoAsync<UserRequestResponse, object>(
                async () =>
            {
                this.logger.LogInformation($"Getting information for user with id: {id}");
                Guid userId = Guid.Empty;
                var u = Guid.TryParse(id, out userId) ? await this.userService.GetByKey(id) : MappingProfile.MapperInstance.Map<UserDTO>(await this.userService.GetByUsername(id));
                UserEditDTO result = MappingProfile.MapperInstance.Map<UserEditDTO>(u);

                result.RoleDTOs = await this.userService.GetUsersSelectableRoles(result);
                return MappingProfile.MapperInstance.Map<UserRequestResponse>(result);
            },
                null, null);
        }

        [HttpGet]
        [Authorize(Roles = Roles.PortalAdministrator)]
        public async Task<IActionResult> Get()
        {
            this.logger.LogInformation("Getting information for all users");

            var users = await this.userService.Get();

            return this.Ok(users);
        }

        [HttpGet("{type}")]
        public async Task<IActionResult> GetByType(int type)
        {
            return await EasyWrapper<object>.RunAutoAsync<object, object>(
                async () =>
            {
                return await this.userService.GetByType(type);
            },
                null, null);
        }

        [HttpGet]
        [Route("~/[controller]/{sessionId}/{needle}/[action]")]
        [AllowAnonymous]
        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        public async Task<IActionResult> GetTargets(Guid sessionId, string needle)
        {
            return await EasyWrapper<EasyList<UserDTO>>.RunAutoAsync<EasyList<UserDTO>, object>(
                async () =>
            {
                var users = await this.userService.GetTargets(sessionId, needle);
                return new EasyList<UserDTO>(users);
            },
                null, null);
        }

        [HttpGet]
        [Route("~/[controller]/session/{sessionId}")]
        public async Task<IActionResult> GetBySessionId(Guid sessionId)
        {
            return await EasyWrapper<UserIdDTO>.RunAutoAsync<UserIdDTO, object>(
                async () =>
                {
                    var id = await this.userService.GetUserIdBySessionId(sessionId);
                    return new UserIdDTO { Id = id };
                },
                null, null);
        }

        [HttpPost]
        [AllowAnonymous]
        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        public async Task<IActionResult> Login([FromBody] UserLoginRequest model)
        {
            return await EasyWrapper<UserLoginDTO>.RunAutoAsync<UserLoginDTO, object>(
                async () =>
            {
                if (this.env.IsStaging())
                {

                    if (model.Username.Equals(Constants.Users.UserSystem, StringComparison.OrdinalIgnoreCase))
                    {
                        var loginDto = await this.userService.Login(model);
                        this.logger.LogInformation($"System user: {model.Username} logged in successfully (no ConfigRules check)");
                        return loginDto;
                    }

                    var user = await this.userService.GetByUsername(model.Username);
                    if (user == null)
                    {
                        throw new EasyException(ErrorCodes.Container.Am.ConfigRulesIsNotAllowedForVoid, "You don't have access to this application, for more details contact support.");
                    }

                    var accountProperties = await this.accountService.GetProperties(user.Void);
                    if (accountProperties == null)
                    {
                        throw new EasyException(ErrorCodes.Container.Am.ConfigRulesIsNotAllowedForVoid, "You don't have access to this application, for more details contact support.");
                    }

                    if ((accountProperties.ConfigRules & 512) != 0) // EConfigRules.StagingAllowed is 512 
                    {
                        var loginDto = await this.userService.Login(model);
                        this.logger.LogInformation($"User: {model.Username} logged in successfully");
                        return loginDto;
                    }
                    else
                    {
                        throw new EasyException(ErrorCodes.Container.Am.ConfigRulesIsNotAllowedForVoid, "You don't have access to this application, for more details contact support.");
                    }
                }
                else
                {
                    var loginDto = await this.userService.Login(model);
                    this.logger.LogInformation($"User: {model.Username} logged in successfully");
                    return loginDto;
                }
            },
                null, null);
        }

        [HttpPost("{applicationKey}")]
        [AllowAnonymous]
        public async Task<IActionResult> LoginDirect([FromBody] UserLoginRequest model, string applicationKey)
        {
            return await EasyWrapper<LoginDirectDTO>.RunAutoAsync<LoginDirectDTO, object>(
                async () =>
                {
                    var connectionIp = this.HttpContext.Connection.RemoteIpAddress;

                    if (connectionIp == null)
                    {
                        throw new EasyException(ErrorCodes.Container.Am.IpNotFound, "Ip was not provided in the request");
                    }

                    var token = await this.userService.LoginDirect(model, applicationKey, connectionIp.MapToIPv4().ToString());

                    this.logger.LogInformation($"User: {model.Username} logged in successfully");
                    return new LoginDirectDTO { Token = token };
                },
                null, null);
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("~/[controller]/{sessionId}/[action]")]
        public async Task<IActionResult> Logout(Guid sessionId)
        {
            // return await EasyWrapper<SessionDTO>.RunAutoAsync<SessionDTO, object>(async () =>
            // {
            this.logger.LogInformation($"Logout: {sessionId} ");

            await this.userService.Logout(sessionId);

            return this.NoContent();

            // },
            // null, null);
        }

        [HttpPost("~/[controller]/{voidx}/[action]")]
        [AllowAnonymous]
        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        public async Task<IActionResult> LoginAs(string voidx, [FromBody] SuperUserLoginRequest model)
        {
            return await EasyWrapper<UserDTO>.RunAutoAsync<UserDTO, object>(
                async () =>
            {
                var userDto = await this.userService.LoginAs(model.SessionId, voidx, model.Void);
                return userDto;
            },
                null, null);
        }

        [HttpPatch]
        [Authorize(Roles = Roles.PortalAdministrator)]
        [Route("~/[controller]/{username}/[action]")]
        public async Task<IActionResult> Password(string username, [FromBody] UserPatchDTO model)
        {
            return await EasyWrapper<UserLoginDTO>.RunAutoAsync<UserLoginDTO, object>(
                async () =>
            {
                model.Username = username;
                this.logger.LogInformation($"Attempting to update password for user: {model.Username}");
                var u = await this.userService.PatchPassword(model);
                this.logger.LogInformation($"Successfully update password for  user: {model.Username}");
                var uu = MappingProfile.MapperInstance.Map<UserLoginDTO>(u);
                if (uu.TypeId == (int)EUserType.dealer)
                {
                    await this.userService.AppendDealer(uu);
                }

                return uu;
            }, null, null);
        }

        [HttpPut]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.E3User, Roles.ShopManager, Roles.UserManager)]
        public async Task<IActionResult> ChangePassword([FromBody] UserChangePasswordRequest model)
        {
            var currentUser = EasyPrincipal.FromContext(this.HttpContext);

            var task = this.User.IsInRole(Roles.PortalAdministrator) && model.Username != currentUser.Username
                ? this.userService.ChangePassword(model)
                : this.userService.ChangeOwnPassword(model);

            return await EasyWrapper<UserDTO>.RunAutoAsync<UserDTO, object>(
                async () =>
            {
                var userDto = await task;

                this.logger.LogInformation($"Password for user: {model.Username} was changed sucessfully");

                return userDto;
            },
                null, null);
        }

        /// <summary>
        /// Called from sso
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPatch]
        [Route("~/[controller]/{username}/changepassword")]
        [AllowAnonymous]
        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        public async Task<IActionResult> PatchPassword([FromBody] UserChangePasswordRequest model)
        {
            return await EasyWrapper<UserDTO>.RunAutoAsync<UserDTO, object>(
                async () =>
            {
                this.logger.LogInformation($"Try patch password for: {model.Username}");

                var userDto = await this.userService.ChangePassword(model);

                this.logger.LogInformation($"Password for user: {model.Username} was patched sucessfully: " + JsonConvert.SerializeObject(userDto));

                return userDto;
            },
                null, null);
        }

        [HttpPost]
        [Route("~/[controller]/{username}/[action]")]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.Positions.Vb, Roles.Positions.Hl, Roles.Positions.Bo)]
        public async Task<IActionResult> Reset(string username, [FromBody] UserResetDTO model)
        {
            return await EasyWrapper<UserDTO>.RunAutoAsync<UserDTO, object>(
                async () =>
            {
                if (model == null)
                {
                    model = new UserResetDTO();
                }

                model.Username = username;

                await this.userService.ResetUser(model, EUserStatus.@new);

                return null;
            },
                null, null);
        }

        [HttpPost]
        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        [AllowAnonymous]
        [Route("~/[controller]/{username}/[action]")]
        public async Task<IActionResult> ResetPassword(string username) => this.Ok(await this.userService.ResetPassword(username));

        [HttpPatch]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.ShopManager, Roles.UserManager)]
        [Route("{username}/{status}")]
        public async Task<IActionResult> Status(string username, int status)
        {
            this.logger.LogInformation($"Attempting to change status: {username} = {status}");
            var u = await this.userService.PatchStatus(username, status);
            this.logger.LogInformation($"Successfully changed status: {username} = {status}");
            return this.Ok(u);
        }

        [HttpPut]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.ShopManager, Roles.UserManager)]
        public async Task<IActionResult> Update([FromBody] UserRequestResponse requestModel)
        {
            return await EasyWrapper<UserDTO>.RunAutoAsync<UserDTO, object>(
                async () =>
            {
                var model = MappingProfile.MapperInstance.Map<UserEditDTO>(requestModel);
                this.logger.LogInformation($"Attempting to update user: {model.Username}");
                var m = MappingProfile.MapperInstance.Map<UserDTO>(model);

                if (m.Id == Guid.Empty)
                {
                    m = await this.userService.Add(m);
                }
                else
                {
                    await this.userService.Update(m);
                }

                this.logger.LogInformation($"Successfully updated user: {model.Username}");

                return m;
            },
                null, null);
        }

        // 2023-03-30 sm - used in BO.userlist.edit
        [HttpPatch]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.Positions.Vb, Roles.Positions.Vl, Roles.Positions.Nl, Roles.Positions.Bo, Roles.Positions.Hl)]
        [Route("~/[controller]/{username}/[action]")]
        public async Task<IActionResult> Update([FromBody] UserPatchDTO model)
        {
            return await EasyWrapper<UserDTO>.RunAutoAsync<UserDTO, object>(
                async () =>
            {
                this.logger.LogInformation($"Attempting to update user: {model.Username}");
                var u = await this.userService.Patch(model);
                this.logger.LogInformation($"Successfully updated user: {model.Username}");
                var uu = MappingProfile.MapperInstance.Map<UserLoginDTO>(u);
                if (uu.TypeId == (int)EUserType.dealer)
                {
                    await this.userService.AppendDealer(uu);
                }

                return uu;
            }, null, null);
        }

        /// <summary>
        /// 2023-03-23 sm - used in BO.userEdit.
        /// </summary>
        /// <param name="username">username.</param>
        /// <param name="roles">roles of user.</param>
        /// <returns><see cref="UserLoginDTO"/>.</returns>
        [HttpPatch]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.Temo.Dealer, Roles.Temo.BackOffice, Roles.Positions.Vb, Roles.Positions.Vl, Roles.Positions.Nl, Roles.Positions.Bo)]
        [Route("~/[controller]/{username}/roles")]
        public async Task<IActionResult> PatchRoles(string username, [FromBody] IEnumerable<string> roles)
        {
            return await EasyWrapper<UserLoginDTO>.RunAutoAsync<UserLoginDTO, object>(
                async () =>
            {
                this.logger.LogInformation($"Attempting to patch roles: {username} = {string.Join(Defaults.DefaultListSeparator, roles)}");

                await this.userService.PatchRoles(username, roles);

                this.logger.LogInformation($"Successfully patch roles: {username}");

                var u = MappingProfile.MapperInstance.Map<UserLoginDTO>(MappingProfile.MapperInstance.Map<UserDTO>(await this.userService.GetByUsername(username)));

                if (u.TypeId == (int)EUserType.dealer)
                {
                    await this.userService.AppendDealer(u);
                }

                return u;
            }, null, null);
        }

        [HttpPost]
        [AllowAnonymous]
        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        public async Task<IActionResult> ValidateTan([FromBody] TanDTO model)
        {
            return await EasyWrapper<TanDTO>.RunAutoAsync<TanDTO, object>(
                async () =>
                {
                    this.logger.LogInformation($"Validating tan for user: {model.Username}");

                    var user = await this.userService.GetByUsername(model.Username);

                    if (!this.userService.CheckPenalties(user))
                    {
                        throw EasyException.WithSupport(ErrorCodes.Container.Am.UserHasPenalty, user.GetPenalty());
                    }

                    var tan = model.Type == EUserStatus.existingCustomer ?
                        await this.userTanService.ValidateTanTyped(model) : await this.userTanService.ValidateTan(model);

                    this.logger.LogInformation($"Successfully validated tan for user: {model.Username}");

                    if (tan.TypeId == (int)EUserStatus.resetPassword)
                    {
                        await this.userService.ActivateSendMail(model.Username, EUserStatus.resetPassword);
                    }

                    if (tan.TypeId == (int)EUserStatus.active)
                    {
                        if (model.SessionId.HasValue)
                        {
                            await this.userService.LoginComplete(model.SessionId.Value);
                        }
                    }

                    return tan;
                },
                null, null);
        }

        [HttpPost]
        [Authorize(Policy = Policies.Authenticated)]
        public async Task<IActionResult> ValidateTanCus([FromBody] TanDTO model)
        {
            if (model.ValidUntil != null)
            {
                // g.p. Convert to german time because there is a mismatch in timezones
                TimeZoneInfo germanTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central European Standard Time");
                model.ValidUntil = TimeZoneInfo.ConvertTime(model.ValidUntil.Value, germanTimeZone);
            }

            return await EasyWrapper<TanDTO>.RunAutoAsync<TanDTO, object>(
                async () =>
                {
                    User user;
                    this.logger.LogInformation($"Validating tan for user: {model.Username}");

                    var token = this.userTanService.GetToken();
                    var username = this.userTanService.DecodeJWTUsername(token);
                    model.Username = username;
                    user = await this.userService.GetByUsername(username);


                    if (!this.userService.CheckPenalties(user))
                    {
                        throw EasyException.WithSupport(ErrorCodes.Container.Am.UserHasPenalty, user.GetPenalty());
                    }

                    var tan = await this.userTanService.ValidateTanTyped(model);

                    this.logger.LogInformation($"Successfully validated tan for user: {model.Username}");

                    if (tan.TypeId == (int)EUserStatus.resetPassword)
                    {
                        await this.userService.ActivateSendMail(model.Username, EUserStatus.resetPassword);
                    }

                    if (tan.TypeId == (int)EUserStatus.active)
                    {
                        if (model.SessionId.HasValue)
                        {
                            await this.userService.LoginComplete(model.SessionId.Value);
                        }
                    }

                    return tan;
                },
                null, null);
        }


        [HttpPost("~/[controller]/[action]")]
        [AllowAnonymous]
        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        public async Task<IActionResult> Initiate(ELearningDTO model)
        {
            return await EasyWrapper<ELearningDTO>.RunAutoAsync<ELearningDTO, object>(
                async () =>
            {
                // Get user details
                User user = await this.userService.GetByUsername(model.Username);
                if (user == null)
                {
                    throw new EasyException(ErrorCodes.Container.Am.UserNotFound,"User not Found for that username");
                }

                if (!this.userService.CheckPenalties(user))
                {
                    throw EasyException.WithSupport(ErrorCodes.Container.Am.UserHasPenalty, user.GetPenalty());
                }


                // Handle the activation code
                var elearning = await this.elearningService.HandleActivationCode(user, model.Username, model.ActivationCode);

                int updatedRows = await this.userService.UpdateUserUnlockDateByEmail(user.Email, elearning.Timestamp);

                if (updatedRows > 0)
                {
                    this.logger.LogInformation($"Successfully updated {updatedRows} users.");
                }
                else
                {
                    this.logger.LogInformation("No users were updated.");
                }

                return MappingProfile.MapperInstance.Map<ELearningDTO>(elearning);
            }, null, null);
        }
    }
}
