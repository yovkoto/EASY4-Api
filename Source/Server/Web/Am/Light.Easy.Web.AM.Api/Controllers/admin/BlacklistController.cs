namespace Light.Easy.Web.AM.Api.Controllers.admin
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
    using Light.Easy.Web.Am.Domain.DTO;
    using Light.Easy.Web.AM.Domain.Filter;
    using Light.Easy.Web.AM.Domain.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;
    using Light.Easy.Domain.Abstractions;

    // Actions in this controller are ordered by their HTTP method
    [Route("~/admin/[controller]/[action]")]
    //[Authorize(Policy = Policies.Authenticated)]
    public class BlacklistController : EasyBaseController
    {
        private readonly ILogger<BlacklistController> logger;
        private readonly ICache cache;

        private readonly Blacklist blacklist;

        public BlacklistController(
            ILogger<BlacklistController> logger,
            ICache cache)
            : base()
        {
            this.logger = logger;
            this.cache = cache;
            this.blacklist = new Blacklist(this.cache);
        }

        // If no username is provided in the request we just create a new user using the info in UserInfo property
        // and auto-generated username and password (first login)

        // If username is provided we do not have to provide the UserInfo field and in this case we just search for the
        // user with the correct username and activate their account
        [HttpPut]
        [Authorize(Roles = Roles.PortalAdministrator)]
        public async Task<IActionResult> Block([FromBody] UserActivationRequest model)
        {
            var currentUser = EasyPrincipal.FromContext(this.HttpContext);

            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
                async () =>
            {
                logger.LogInformation($"Attempting to activate user: {model.Username}");
                await userService.ActivateUser(model, _void);
                logger.LogInformation($"Successfully activated user: {model.Username}");
                return new VoidResponseDTO();
            }, null, null);
        }
    }
}
