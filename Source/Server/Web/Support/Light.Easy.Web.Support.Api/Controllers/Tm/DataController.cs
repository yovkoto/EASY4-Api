namespace Light.Easy.Web.Support.Api.Controllers.Tm
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.Support.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    // only for e3.UI - self change
    [Route("tm/[controller]/[action]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class DataController : EasyBaseController
    {
        private readonly ILogger<DataController> logger;
        private readonly ITmDataService tmService;

        public DataController(
            ILogger<DataController> logger,
            ITmDataService tmService)
            : base()
        {
            this.logger = logger;
            this.tmService = tmService;
        }

        [HttpGet]
        [Route("{orderId}")]
        public async Task<IActionResult> Order(Guid orderId) =>
            await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContext>(
                async () =>
                {
                    return BaseWrapperResponse.Ok(await this.tmService.GetOrder(orderId));
                },
                new OperationContext() { Principal = EasyPrincipal.FromContext(this.HttpContext) },
                null);
    }
}
