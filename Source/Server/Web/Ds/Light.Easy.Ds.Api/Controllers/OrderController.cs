namespace Light.Easy.Ds.Api.Controllers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Ds.BusinessLogic.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using static Light.Easy.Domain.Common.Constants;

    [Route("[controller]/[action]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class OrderController : EasyBaseController
    {
        private readonly IOrderService orderService;
        private readonly ILogger<OrderController> logger;

        public OrderController(IOrderService orderService, ILogger<OrderController> logger)
        {
            this.orderService = orderService;
            this.logger = logger;
        }

        [HttpGet("{orderId}")]
        [AllowAnonymous]
        public async Task<IActionResult> Zip(Guid orderId)
        {
            try
            {
                return this.File(await this.orderService.Zip(orderId), HttpContentType.ApplicationZip);
            }
            catch
            {
                this.logger.LogError($"Failed to download: archive-{orderId.ToString().ToLower()}.json");
            }

            return this.NotFound();
        }
    }
}
