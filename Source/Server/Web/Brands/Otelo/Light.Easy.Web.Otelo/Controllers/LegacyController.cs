namespace Light.Easy.Web.Otelo.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using Light.Easy.Web.Otelo.BusinessLogic.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model.Legacy;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    [Route("[controller]")]
    [ApiController]
    public class LegacyController : Controller
    {
        IBrandContainerService brandService;
       // private readonly ILegacyService legacyService;
        private readonly ILogger<LegacyController> logger;

        public LegacyController(/*ILegacyService legacyService,*/ ILogger<LegacyController> logger, IBrandContainerService brandService)
        {
            this.brandService = brandService;
           // this.legacyService = legacyService;
            this.logger = logger;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> ImeiRegister(OperationContextTyped<List<ImeiRegister>> context)
        {
            return await EasyWrapper<ImeiRegister>.RunAuto<ImeiRegister, OperationContextTyped<List<ImeiRegister>>>(() =>
            {
                context.Principal = EasyPrincipal.FromContext(HttpContext);

                return ((OteloBrandService)this.brandService)
                    .ImeiRegister(context.Unwrap()).GetAwaiter().GetResult();
            },
            context,
            null);
        }


        [HttpGet("cancellation/contract/{msisdn}")]
        public async Task<IActionResult> ContractCancellation(OperationContextTyped<TerminateContract> context)
        {
            return await EasyWrapper<TerminateContract>.RunAuto<TerminateContract, OperationContextTyped<TerminateContract>>(() =>
            {
                context.Principal = EasyPrincipal.FromContext(HttpContext);

                return ((OteloBrandService)this.brandService)
                    .TerminateContract(context.Unwrap()).GetAwaiter().GetResult();
            },
            context,
            null);
        }

        [HttpGet("cancellation/renew/{msisdn}")]
        public async Task<IActionResult> ContractRenew(OperationContextTyped<RevokeRenewContract> context)
        {
            return await EasyWrapper<RevokeRenewContract>.RunAuto<RevokeRenewContract, OperationContextTyped<RevokeRenewContract>>(() =>
            {
                context.Principal = EasyPrincipal.FromContext(HttpContext);

                return ((OteloBrandService)this.brandService)
                    .RevokeRenewContract(context.Unwrap()).GetAwaiter().GetResult();
            },
            context,
            null);
        }

        [HttpGet("cancellation/tariff/{msisdn}")]
        public async Task<IActionResult> CancelChangeTariff(OperationContextTyped<CancelChangeTariff> context)
        {
            return await EasyWrapper<CancelChangeTariff>.RunAuto<CancelChangeTariff, OperationContextTyped<CancelChangeTariff>>(() =>
            {
                context.Principal = EasyPrincipal.FromContext(HttpContext);

                return ((OteloBrandService)this.brandService)
                    .CancelChangeTariff(context.Unwrap()).GetAwaiter().GetResult();
            },
            context,
            null);
        }
    }
}
