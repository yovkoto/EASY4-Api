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

    [Route("account/[action]")]
    [AllowAnonymous]
    public class AccountPublicController : EasyBaseController
    {
        private readonly ILogger<AccountController> logger;

        private readonly IAccountService accountService;
        private readonly IUserService userService;

        public AccountPublicController(
            ILogger<AccountController> logger,
            IAccountService accountService,
            IUserService userService) : base()
        {
            this.logger = logger;
            this.accountService = accountService;
            this.userService = userService;
        }

        [HttpGet("{id}")]
        [Security(SecurityRuleIp.Rules.AllPartner, ESecurityType.valdiateIp)]
        public async Task<IActionResult> CheckRms(string id)
        {
            return await EasyWrapper<AccountRmsResponse>.RunAutoAsync<AccountRmsResponse, object>(async () =>
            {
                return await this.accountService.CheckRms(id);
            },
            null, null);
        }
    }
}
