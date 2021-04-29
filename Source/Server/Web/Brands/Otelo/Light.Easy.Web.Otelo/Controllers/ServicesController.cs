namespace Light.Easy.Web.Otelo.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;

    [ApiController]
    [Route("[controller]")]
    public class ServicesController : EasyBaseController
    {
        IBrandContainerService brandService;
        private readonly ILogger<CustomerController> logger;

        public ServicesController(IBrandContainerService brandService,
            ILogger<CustomerController> logger)
        {
            this.brandService = brandService;
            this.logger = logger;
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> ValidateAddress(OperationContextTyped<Domain.Model.Validation.Address> context)
        {
            return await EasyWrapper<Domain.Model.Validation.Address>.RunAutoAsync<Domain.Model.Validation.Address, object>(async () =>
            {
                return await ((OteloBrandService)this.brandService).ValidateAddressAsync(context.Unwrap(HttpContext));
            },
            null, null);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> ValidatePayment(OperationContextTyped<Domain.Model.Validation.Payment> context)
        {
            return await EasyWrapper<Domain.Model.Validation.Payment>.RunAutoAsync<Domain.Model.Validation.Payment, object>(async () =>
            {
                return await ((OteloBrandService)this.brandService).ValidatePaymentAsync(context.Unwrap(HttpContext));
            },
            null, null);
        }
    }
}
