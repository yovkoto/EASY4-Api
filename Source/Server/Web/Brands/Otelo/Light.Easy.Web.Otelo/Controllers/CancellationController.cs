namespace Light.Easy.Web.Otelo.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Otelo.BusinessLogic.Abstractions;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [ApiController]
    [Route("{controller}")]
    public class CancellationController : WebStoreController
    {
        private readonly IBrandContainerService brandService;
        private readonly IContractCancellationService contractCancellationService;

        public CancellationController(
            IBrandContainerService brandService,
            IContractCancellationService contractCancellationService)
        {
            this.brandService = brandService;
            this.contractCancellationService = contractCancellationService;
        }

        [HttpPost(nameof(Termination))]
        public async Task<object> Termination(OperationContextTyped<CustomerLogin> context)
        {
            context.principal = EasyPrincipal.FromContext(HttpContext);

            var contractCancellation = await this.contractCancellationService.SetTerminationCancellation(context.Unwrap());

            return contractCancellation;
        }

        [HttpPost(nameof(Dismissal))]
        public async Task<object> Dismissal(OperationContextTyped<CustomerLogin> context)
        {
            context.principal = EasyPrincipal.FromContext(HttpContext);

            var contractCancellation = await this.contractCancellationService.SetDismissalCancellation(context.Unwrap());

            return contractCancellation;
        }
    }
}
