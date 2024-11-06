namespace Light.Easy.Osf.Api.Controllers
{
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Fraud.Abstractions;
    using Light.Easy.Fraud.Domain.Model;
    using Light.Easy.Fraud.Domain.Mongo;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.ServicePin;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.ModelBinding;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    [Route("[controller]")]
    public class ServicepinController : Controller
    {
        private readonly ILogger<ServicepinController> logger;
        private readonly IServicePinService servicePinService;

        public ServicepinController(
            ILogger<ServicepinController> logger,
            IServicePinService servicePinService)
        {
            this.logger = logger;
            this.servicePinService = servicePinService;
        }

        [Route("check/{ban}")]
        [HttpGet]
        public async Task<IActionResult> Check(string ban)
        {
            return await EasyWrapper<ServicePinActiveResponse>.RunAutoAsync<ServicePinActiveResponse, object>(
                async () =>
                {
                    var oc = OperationContext.CreateInstanceFromHttp(this.HttpContext);

                    oc.Model = ban;

                    var res = await this.servicePinService.Can(oc);

                    return res;
                },
                null,
                null);
        }

        [Route("[action]/{msisdn}/{ban}")]
        [HttpGet]
        public async Task<IActionResult> Initiate(string msisdn, string ban)
        {
            return await EasyWrapper<ServicePinMask>.RunAutoAsync<ServicePinMask, object>(
                async () =>
                {
                    var oc = OperationContext.CreateInstanceFromHttp(this.HttpContext);

                    oc.Model = ban;

                    return await this.servicePinService.Initiate(oc);
                },
                null,
                null);
        }

        [Route("[action]/{msisdn}/{ban}")]
        [HttpPost]
        public async Task<IActionResult> Validate(string msisdn, string ban, [FromBody] ServicePinValidateRequest model)
        {
            return await EasyWrapper<ServicePinValidateResponse>.RunAutoAsync<ServicePinValidateResponse, object>(
                async () =>
                {
                    var oc = OperationContext.CreateInstanceFromHttp(this.HttpContext);

                    oc.Model = model;

                    return await this.servicePinService.Validate(ban, oc);
                },
                null,
                null);
        }
    }
}
