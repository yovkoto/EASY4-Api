namespace Light.Easy.Osf.Api.Controllers
{
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Fraud.Abstractions;
    using Light.Easy.Fraud.Domain.Mongo;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.ServicePin;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    public class ServicepinController : Controller
    {
        private readonly IFraudService fraudService;
        private readonly ILogger<ServicepinController> logger;
        private readonly IServicePinService servicePinService;

        public ServicepinController(
            ILogger<ServicepinController> logger,
            IFraudService fraudService,
            IServicePinService servicePinService)
        {
            this.logger = logger;
            this.fraudService = fraudService;
            this.servicePinService = servicePinService;
        }

        [Route("check/{ban}")]
        [HttpGet]
        public async Task<IActionResult> ServicepinCheck(string ban)
        {
            return await EasyWrapper<ApiResponse>.RunAutoAsync<ApiResponse, object>(
                async () =>
                {
                    var oc = OperationContext.CreateInstanceFromHttp(this.HttpContext);

                    oc.Model = ban;

                    return await this.servicePinService.Can(oc);
                },
                null,
                null);
        }
    }
}
