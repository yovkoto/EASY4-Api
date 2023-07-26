namespace Light.Easy.Dsl.Web.Controllers
{
    using Amazon.Auth.AccessControlPolicy;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Light.Easy.Dsl.BusinessLogic;
    using System.Threading.Tasks;

    [ApiController]
    [Authorize(Policy = Policies.Authenticated)]
    public class CustomerController : Controller
    {
        private readonly IBrandContainerService _brandService;
        private readonly ILogger<CustomerController> _logger;

        public CustomerController(IBrandContainerService brandService, ILogger<CustomerController> logger)
        {
            _logger = logger;
            _brandService = brandService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Login(OperationContextTyped<CustomerLogin> context)
        {
            return await EasyWrapper<ProcessDTO>.RunAuto(
                () =>
                {
                    context.Principal = EasyPrincipal.FromContext(HttpContext);

                    _logger.LogInformation($"login for: {context.model.Username}");

                    return ((DslBrandService)this._brandService).Login(context.Unwrap()).GetAwaiter().GetResult();
                },
                context,
                null);
        }
    }
}
