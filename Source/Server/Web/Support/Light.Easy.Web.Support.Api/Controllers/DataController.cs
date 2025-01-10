namespace Light.Easy.Web.Support.Api.Controllers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    // only for e3.UI - self change
    [Route("[controller]/[action]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class DataController : EasyBaseController
    {
        private readonly ILogger<DataController> logger;

        public DataController(
            ILogger<DataController> logger)
            : base()
        {
            this.logger = logger;
        }


        [HttpGet]
        [Route("~/[controller]/{orderId}")]
        public async Task<IActionResult> Order(Guid orderId)
        {
            return null;
        }
    }
}
