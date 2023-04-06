namespace Light.Easy.Web.Am.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.Domain.DTO;
    using Light.Easy.Web.Am.Domain.Filter;
    using Light.Easy.Web.Am.Domain.Models;
    using Light.Easy.Web.AM.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;
    using System;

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
            IUserService userService) : base()
        {
            this.logger = logger;
            this.accountService = accountService;
            this.userService = userService;
        }

        [HttpPatch]
        //[Authorize(Roles = Roles.PortalAdministrator)]
        [Route("~/account/{id}/properties/tanauth/{value}")]
        [Security(SecurityRuleIp.Rules.AllPartner, ESecurityType.valdiateIp)]
        public async Task<IActionResult> TanAuth(string id, string value)
        {
            return await EasyWrapper<AccountPropertiesDTO>.RunAutoAsync<AccountPropertiesDTO, object>(async () =>
            {
                var m = new PropertyMapperModel()
                {
                    Id = id,
                    Properties = new System.Collections.Generic.Dictionary<string, object>()
                    {
                        { "TanAuthExCustomer" , value != null && value == "1" ? true : false},
                        { "TanAuthDateSet" , value != null && value == "1" ? (DateTime?) DateTime.Now : null}
                    }
                };

                return await this.accountService.ApplyPropertiesProperties(m);
            },
            null, null);
        }
    }
}
