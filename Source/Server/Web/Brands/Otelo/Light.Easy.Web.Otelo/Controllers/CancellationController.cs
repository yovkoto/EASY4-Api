namespace Light.Easy.Web.Otelo.Controllers
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [ApiController]
    [Route("{controller}")]
    public class CancellationController : EasyBaseController
    {
        private readonly Light.Easy.Web.Otelo.BusinessLogic.Abstractions.ICustomerService customerService;

        public CancellationController(
            Light.Easy.Web.Otelo.BusinessLogic.Abstractions.ICustomerService customerService)
        {
            this.customerService = customerService;
        }

        [HttpPost(nameof(Termination))]
        public async Task<object> Termination(OperationContextTyped<CustomerLogin> context)
        {
            context.Principal = EasyPrincipal.FromContext(HttpContext);

            var contractCancellation = await this.customerService.SetTerminationCancellation(context.Unwrap(), default);

            return contractCancellation;
        }

        [HttpPost(nameof(Dismissal))]
        public async Task<object> Dismissal(OperationContextTyped<CustomerLogin> context)
        {
            context.Principal = EasyPrincipal.FromContext(HttpContext);

            var contractCancellation = await this.customerService.SetDismissalCancellation(context.Unwrap(), default);

            return contractCancellation;
        }
    }
}
