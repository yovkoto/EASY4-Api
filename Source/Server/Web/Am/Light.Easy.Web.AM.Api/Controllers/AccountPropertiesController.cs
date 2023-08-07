namespace Light.Easy.Web.Am.Api.Controllers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.AM.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    [Route("account")]
    [Authorize(Policy = Policies.Authenticated)]
    public class AccountPropertiesController : EasyBaseController
    {
        private readonly ILogger<AccountController> logger;

        private readonly IAccountService accountService;
        private readonly IUserService userService;

        public AccountPropertiesController(
            ILogger<AccountController> logger,
            IAccountService accountService,
            IUserService userService)
            : base()
        {
            this.logger = logger;
            this.accountService = accountService;
            this.userService = userService;
        }

        [HttpPatch]
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.BO.FM)]
        [Route("~/account/{id}/properties/tanauth/{value}")]
        public async Task<IActionResult> TanAuth(string id, string value)
        {
            return await EasyWrapper<AccountPropertiesDTO>.RunAutoAsync<AccountPropertiesDTO, object>(
                async () =>
            {
                var m = new PropertyMapperModel()
                {
                    Id = id,
                    Properties = new System.Collections.Generic.Dictionary<string, object>()
                    {
                        { "TanAuthExCustomer" , value != null && value == "1" ? true : false},
                        { "TanAuthDateSet" , value != null && value == "1" ? (DateTime?)DateTime.Now : null}
                    }
                };

                return await this.accountService.ApplyPropertiesProperties(m);
            },
                null, null);
        }
    }
}
