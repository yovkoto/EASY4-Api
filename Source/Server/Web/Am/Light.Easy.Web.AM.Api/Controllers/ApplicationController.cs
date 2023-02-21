namespace Light.Easy.Web.AM.Api.Controllers
{
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.AM.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    [Authorize]
    [Route("[controller]")]
    public class ApplicationController : EasyBaseController
    {
        private readonly ILogger<ApplicationController> logger;
        private readonly IAccessTokenService accessTokenService;
        private readonly IAccessIpService accessIpService;

        public ApplicationController(ILogger<ApplicationController> logger,
            IAccessTokenService accessTokenService,
            IAccessIpService accessIpService)
        {
            this.logger = logger;
            this.accessTokenService = accessTokenService;
            this.accessIpService = accessIpService;
        }
    }
}
