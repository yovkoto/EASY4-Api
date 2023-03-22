namespace Light.Easy.Web.AM.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.Am.Domain.DTO;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain.Filter;
    using Light.Easy.Web.AM.Domain.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;
    using Newtonsoft.Json;
    using Light.Easy.Domain.Common.Extensions;

    // only for e3.UI - self change 
    [Route("[controller]/[action]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class ProfileController : EasyBaseController
    {
        private readonly ILogger<UserController> logger;
        private readonly IUserService userService;
        private readonly IUserTanService userTanService;

        public ProfileController(ILogger<UserController> logger,
            IUserService userService,
            IUserTanService userTanService) : base()
        {
            this.logger = logger;
            this.userService = userService;
            this.userTanService = userTanService;
        }

        [HttpPatch]
        [Route("~/[controller]/{username}/[action]")]
        public async Task<IActionResult> ChangePassword(string username, [FromBody] UserChangePasswordRequest model)
        {
            return await EasyWrapper<UserDTO>.RunAutoAsync<UserDTO, object>(async () =>
            {
                CheckAuth(username);

                var currentUser = EasyPrincipal.FromContext(HttpContext);

                var userDto = await this.userService.ChangeOwnPassword(model);

                this.logger.LogInformation($"Password for user: {model.Username} was changed sucessfully");

                return userDto;
            },
            null, null);
        }

        [HttpGet]
        [Route("~/[controller]/{username}")]
        public async Task<IActionResult> Get(string username)
        {
            return await EasyWrapper<UserRequestResponse>.RunAutoAsync<UserRequestResponse, object>(async () =>
            {
                this.logger.LogInformation($"Getting information for user with id: {username}");

                CheckAuth(username);

                Guid userId = Guid.Empty;

                var u = MappingProfile.MapperInstance.Map<UserDTO>(await this.userService.GetByUsername(username));

                UserEditDTO result = MappingProfile.MapperInstance.Map<UserEditDTO>(u);

                result.RoleDTOs = await this.userService.GetUsersSelectableRoles(result);

                return MappingProfile.MapperInstance.Map<UserRequestResponse>(result);
            },
            null, null);
        }

        [HttpPatch]
        [Route("~/[controller]/{username}/[action]")]
        public async Task<IActionResult> Update(string username, [FromBody] ProfilePatchDTO model)
        {
            return await EasyWrapper<UserDTO>.RunAutoAsync<UserDTO, object>(async () =>
            {
                var b = await this.GetBodyAsync();

                this.logger.LogInformation($"Attempting to update user: {model.Username}");

                CheckAuth(model.Username);

                var u = await this.userService.ApplyProperties(new PropertyMapperModel() { 
                    Id = model.Username,
                    Properties = model.ToDictionary()
                });

                this.logger.LogInformation($"Successfully updated user: {model.Username}");

                var uu = MappingProfile.MapperInstance.Map<UserLoginDTO>(u);

                if (uu.TypeId == (int)EUserType.dealer)
                {
                    await this.userService.AppendDealer(uu);
                }
                return uu;
            }, null, null);
        }

        // Todo: sm - move globaly
        private void CheckAuth(string username)
        {
            if (User.Identity.Name != username)
                throw new EasyException(ErrorCodes.Security.SelfAccessError);
        }
    }
}
