namespace Light.Easy.Web.AM.Api.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.BusinessLogic;
    using Light.Easy.Web.AM.Domain;
    using Light.Easy.Web.EPM.Domain;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using static Light.Easy.Domain.Common.Constants;

    [Route("[controller]/[action]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class AccessController : EasyBaseController
    {
        private readonly ILogger<AccessController> logger;
        private readonly IAccessService accessService;
        private readonly IIPCheck ipCheck;

        public AccessController(
            ILogger<AccessController> logger, IAccessService accessService, IIPCheck ipCheck)
            : base()
        {
            this.logger = logger;
            this.accessService = accessService;
            this.ipCheck = ipCheck;
        }

        [HttpGet("{applicationKey}")]
        public async Task<IActionResult> Check(string applicationKey)
        {
            var currentUser = EasyPrincipal.FromContext(this.HttpContext);

            return await EasyWrapper<EasyList<AccountFitLevel>>.RunAutoAsync<EasyList<AccountFitLevel>, object>(
                async () =>
            {
                var tokenExists = this.HttpContext.Request.Headers.TryGetValue("Token", out var accessToken);

                if (!tokenExists)
                {
                    throw new EasyException(ErrorCodes.Container.Am.AccessTokenNotFound, "Access token was not provided in the request");
                }

                var connectionIp = this.HttpContext.Connection.RemoteIpAddress;

                if (connectionIp == null)
                {
                    throw new EasyException(ErrorCodes.Container.Am.IpNotFound, "Ip was not provided in the request");
                }

                var accounts = await this.accessService.GetAccounts(currentUser, accessToken.First(), applicationKey, connectionIp.MapToIPv4().ToString());
                return new EasyList<AccountFitLevel>(accounts);
            },
                null, null);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> CheckExternal()
        {
            return await EasyWrapper<CheckExternalCm>.RunAutoAsync<CheckExternalCm, object>(
                async () =>
                {
                    var tokenExists = this.HttpContext.Request.Headers.TryGetValue("Authorization", out var accessToken);
                    if (!tokenExists)
                    {
                        throw new EasyException(
                            ErrorCodes.Container.Am.AccessTokenNotFound,
                            "Access token was not provided in the request");
                    }

                    var ipExists = this.HttpContext.Request.Headers.TryGetValue("userip", out var ip);
                    if (!ipExists)
                    {
                        throw new EasyException(
                            ErrorCodes.Container.Am.IpNotFound,
                            "IP was not in the request");
                    }

                    var checkExternal = this.accessService.CheckCmExternalAccess(accessToken.First(), ip);

                    return await checkExternal;
                }, null, null);
        }
    }
}
