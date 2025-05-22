namespace Light.Easy.Ds.Api.Controllers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Ds.BusinessLogic;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    [Route("[controller]/[action]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class CallbackController : EasyBaseController
    {
        private ILogger<SignerController> logger;

        public CallbackController(ILogger<SignerController> logger)
        {
            this.logger = logger;
        }

        [HttpPost("{orderId}")]
        public async Task<IActionResult> Trigger(Guid orderId)
        {
            this.logger.LogInformation($"Manually trigger callback for order: {orderId}");

            await CallbackHandlerService.ExecuteRequest(orderId);

            return this.Ok();
        }

        [HttpDelete("{orderId}")]
        public IActionResult Remove(Guid orderId)
        {
            CallbackHandlerService.RemoveCallbackRequestData(orderId);
            return this.Ok();
        }

        [HttpDelete]
        public IActionResult Clear()
        {
            CallbackHandlerService.ClearCallbacks();
            return this.Ok();
        }
    }
}
