namespace Light.Easy.Web.AM.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.Am.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Primitives;
    using System;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    [Route("[controller]/[action]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class AccessController : EasyBaseController
    {
        private readonly ILogger<AccessController> logger;
        private readonly IAccessService accessService;

        public AccessController(
            ILogger<AccessController> logger, IAccessService accessService) : base()
        {
            this.logger = logger;
            this.accessService = accessService;
        }

        [HttpGet("{applicationKey}")]
        public async Task<IActionResult> Check(string applicationKey)
        {
            var currentUser = EasyPrincipal.FromContext(HttpContext);

            return await EasyWrapper<EasyList<AccountFitLevel>>.RunAutoAsync<EasyList<AccountFitLevel>, object>(async () =>
            {
                var tokenExists = HttpContext.Request.Headers.TryGetValue("Token", out var accessToken);

                if (!tokenExists)
                {
                    throw new EasyException(ErrorCodes.Container.Am.AccessTokenNotFound, "Access token was not provided in the request");
                }

                var connectionIp = HttpContext.Connection.RemoteIpAddress;

                if (connectionIp == null)
                {
                    throw new EasyException(ErrorCodes.Container.Am.IpNotFound, "Ip was not provided in the request");
                }

                var accounts = await this.accessService.GetAccounts(currentUser, accessToken.First(), applicationKey, connectionIp.MapToIPv4().ToString());
                return new EasyList<AccountFitLevel>
                {
                    Data = accounts
                };
            },
            null, null);
        }
    }
}
