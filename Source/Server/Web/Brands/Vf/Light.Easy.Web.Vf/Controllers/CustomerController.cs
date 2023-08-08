namespace Light.Easy.Web.Vf.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Vf.BusinessLogic;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    [ApiController]
    [Authorize(Policy = Policies.Authenticated)]
    public class CustomerController : Controller
    {
        private readonly IBrandContainerService _brandService;
        private readonly ILogger<CustomerController> _logger;

        public CustomerController(IBrandContainerService brandService, ILogger<CustomerController> logger)
        {
            this._logger = logger;
            this._brandService = brandService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Login(OperationContextTyped<CustomerLogin> context)
        {
            return await EasyWrapper<ProcessDTO>.RunAuto<ProcessDTO, OperationContextTyped<CustomerLogin>>(
                () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                this._logger.LogInformation($"login for: {context.model.Username}");

                return ((VfBrandService)this._brandService).Login(context.Unwrap()).GetAwaiter().GetResult();
            },
                context,
                null);
        }
    }
}
