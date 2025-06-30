namespace Light.Easy.Web.AM.Api.Controllers
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    [Route("~/admin/[controller]/[action]")]
    [Authorize(Roles = Roles.PortalAdministrator)]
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
        [HttpPut("{key}")]
        [Authorize(Roles = Roles.PortalAdministrator)]
        public async Task<IActionResult> Block(string key)
        {
            var currentUser = EasyPrincipal.FromContext(this.HttpContext);

            return await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, object>(
                async () =>
            {
                var o = await this.blacklist.BlockTokenAsync(currentUser, key);

                return new BaseWrapperResponse() { Data = o };
            }, null, null);
        }
    }
}
