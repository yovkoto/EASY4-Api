namespace Light.Easy.Web.Otelo.Controllers
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using Light.Easy.Web.Otelo.Domain.Model.Legacy;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using static Light.Easy.Web.Otelo.Domain.Request.ImeiRegisterRequest;

    [Route("[controller]")]
    [ApiController]
    [Authorize(Policy = Policies.Authenticated)]
    public class LegacyController : Controller
    {
        private IBrandContainerService brandService;

        // private readonly ILegacyService legacyService;
        private readonly ILogger<LegacyController> logger;

        public LegacyController(/*ILegacyService legacyService,*/ ILogger<LegacyController> logger, IBrandContainerService brandService)
        {
            this.brandService = brandService;

            // this.legacyService = legacyService;
            this.logger = logger;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> ImeiRegister(OperationContextTyped<ImeiRegistration> context)
        {
            var a = await EasyWrapper<ImeiRegisterResult>.RunAuto<ImeiRegisterResult, OperationContextTyped<ImeiRegistration>>(
                () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                return ((OteloBrandService)this.brandService)
                    .ImeiRegister(context.Unwrap()).GetAwaiter().GetResult();
            },
                context,
                null);

            return a;
        }

        [HttpGet("cancellation/contract/{msisdn}")]
        public async Task<IActionResult> ContractCancellation(OperationContextTyped<TerminateContractGet> context)
        {
            return await EasyWrapper<TerminateContractGet>.RunAuto<TerminateContractGet, OperationContextTyped<TerminateContractGet>>(
                () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                return ((OteloBrandService)this.brandService)
                    .TerminateContractGet(context.Unwrap()).GetAwaiter().GetResult();
            },
                context,
                null);
        }

        [HttpGet("cancellation/renew/{msisdn}")]
        public async Task<IActionResult> ContractRenew(OperationContextTyped<RevokeRenewContract> context)
        {
            return await EasyWrapper<RevokeRenewContract>.RunAuto<RevokeRenewContract, OperationContextTyped<RevokeRenewContract>>(
                () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                return ((OteloBrandService)this.brandService)
                    .RevokeRenewContract(context.Unwrap()).GetAwaiter().GetResult();
            },
                context,
                null);
        }

        [HttpGet("cancellation/tariff/{msisdn}")]
        public async Task<IActionResult> CancelChangeTariff(OperationContextTyped<CancelChangeTariff> context)
        {
            return await EasyWrapper<CancelChangeTariff>.RunAuto<CancelChangeTariff, OperationContextTyped<CancelChangeTariff>>(
                () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                return ((OteloBrandService)this.brandService)
                    .CancelChangeTariff(context.Unwrap()).GetAwaiter().GetResult();
            },
                context,
                null);
        }

        [HttpPut("cancellation/contract/{msisdn}")]
        public async Task<IActionResult> ContractCancellationPut(OperationContextTyped<TerminateContractPut> context)
        {
            return await EasyWrapper<TerminateContractPut>.RunAuto<TerminateContractPut, OperationContextTyped<TerminateContractPut>>(
                () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                return ((OteloBrandService)this.brandService)
                    .TerminateContractPut(context.Unwrap()).GetAwaiter().GetResult();
            },
                context,
                null);
        }

        [HttpPut("cancellation/renew/{msisdn}")]
        public async Task<IActionResult> ContractRenewPut(OperationContextTyped<RevokeRenewContract> context)
        {
            return await EasyWrapper<RevokeRenewContract>.RunAuto<RevokeRenewContract, OperationContextTyped<RevokeRenewContract>>(
                () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                return ((OteloBrandService)this.brandService)
                    .RevokeRenewContractPut(context.Unwrap()).GetAwaiter().GetResult();
            },
                context,
                null);
        }

        [HttpPut("cancellation/tariff/{msisdn}")]
        public async Task<IActionResult> CancelChangeTariffPut(OperationContextTyped<CancelChangeTariff> context)
        {
            return await EasyWrapper<CancelChangeTariff>.RunAuto<CancelChangeTariff, OperationContextTyped<CancelChangeTariff>>(
                () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                return ((OteloBrandService)this.brandService)
                    .CancelChangeTariffPut(context.Unwrap()).GetAwaiter().GetResult();
            },
                context,
                null);
        }
    }
}
