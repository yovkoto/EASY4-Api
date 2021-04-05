namespace Light.Easy.Web.Otelo.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Otelo.BusinessLogic.Abstractions;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Threading.Tasks;

    [ApiController]
    [Route("{controller}")]
    public class CancellationController : WebStoreController
    {
        IBrandContainerService brandService;
        private readonly IContractCancellationService contractCancellationService;

        //ICustomerService customerService;

        public CancellationController(
            IBrandContainerService brandService,
            IContractCancellationService contractCancellationService)
        {
            this.brandService = brandService;
            this.contractCancellationService = contractCancellationService;

            //this.customerService = customerService;
        }

        [HttpGet(nameof(Termination))]
        public async Task<object> Termination(OperationContext operation)
        {
            operation.principal = EasyPrincipal.FromContext(HttpContext);
            var contractCancellation = await this.contractCancellationService.SetCancellation(operation);

            return default;
        }

        [HttpGet(nameof(Dismissal))]
        public async Task<object> Dismissal()
        {
            throw new NotImplementedException();
        }
    }
}
