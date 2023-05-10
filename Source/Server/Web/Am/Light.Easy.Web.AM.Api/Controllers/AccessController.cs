namespace Light.Easy.Web.AM.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.Am.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Components;
    using Microsoft.Extensions.Logging;

    [Route("[controller]/[action]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class AccessController : EasyBaseController
    {
        private readonly ILogger<AccessController> logger;

        private readonly IAccountService accountService;

        public AccessController(
            ILogger<AccessController> logger) : base()
        {
            this.logger = logger;
        }
    }
}
