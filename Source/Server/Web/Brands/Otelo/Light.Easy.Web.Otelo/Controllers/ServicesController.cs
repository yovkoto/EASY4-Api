namespace Light.Easy.Web.Otelo.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    [Authorize(Policy = Policies.Authenticated)]
    public class ServicesController : EasyBaseController
    {
        private IBrandContainerService brandService;
        private readonly ILogger<CustomerController> logger;

        public ServicesController(
            IBrandContainerService brandService,
            ILogger<CustomerController> logger)
        {
            this.brandService = brandService;
            this.logger = logger;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> ValidateAddress(OperationContextTyped<Domain.Model.Validation.Address> context)
        {
            return await EasyWrapper<Domain.Model.Validation.Address>.RunAutoAsync<Domain.Model.Validation.Address, object>(
                async () =>
            {
                return await ((OteloBrandService)this.brandService).ValidateAddressAsync(context.Unwrap(this.HttpContext));
            },
                null, null);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> ValidatePayment(OperationContextTyped<Domain.Model.Validation.Payment> context)
        {
            return await EasyWrapper<Domain.Model.Validation.Payment>.RunAutoAsync<Domain.Model.Validation.Payment, object>(
                async () =>
            {
                return await ((OteloBrandService)this.brandService).ValidatePaymentAsync(context.Unwrap(this.HttpContext));
            },
                null, null);
        }

        [HttpGet]
        [Route("mnp-providers")]
        public async Task<IActionResult> MnpProviders()
        {
            return await EasyWrapper<MnpProviderDTO>.RunAuto<MnpProviderDTO, object>(
                () =>
            {
                OperationContext oc = OperationContext.CreateInstanceFromHttp(this.HttpContext, c =>
                {
                });

                return ((OteloBrandService)this.brandService).GetMnpProvidersAsync(oc).GetAwaiter().GetResult();
            },
                null, null);
        }
    }
}
