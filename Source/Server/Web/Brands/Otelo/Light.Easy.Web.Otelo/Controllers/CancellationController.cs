namespace Light.Easy.Web.Otelo.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [Authorize(Policy = Policies.Authenticated)]
    public class CancellationController : EasyBaseController
    {
        // private readonly BusinessLogic.Abstractions.ICustomerService customerService;
        private readonly BusinessLogic.Abstractions.IContractCancellationService cancellationService;

        public CancellationController(BusinessLogic.Abstractions.IContractCancellationService cancellationService)
        {
            this.cancellationService = cancellationService;
        }

        [HttpGet]
        [Route("{msisdn}/contract/termination")]
        public async Task<IActionResult> GetContractTermination(
            OperationContextTyped<object> context,
            string msisdn)
        {
            return await EasyWrapper<CustomerContractTerminationCancellation>.RunAutoAsync<CustomerContractTerminationCancellation, OperationContextTyped<object>>(
                async () =>
            {
                return await this.cancellationService.GetContractTermination(context.UnwrapTypedClient(this.HttpContext, msisdn), default);
            },
                context,
                null);
        }

        [HttpGet]
        [Route("{msisdn}/contract/dismissal")]
        public async Task<IActionResult> GetContractDismissal(
            OperationContextTyped<object> context,
            string msisdn)
        {
            return await EasyWrapper<CustomerContractDismissalCancellation>.RunAutoAsync<CustomerContractDismissalCancellation, OperationContextTyped<object>>(
                async () =>
            {
                return await this.cancellationService.GetContractDismissal(context.UnwrapTypedClient(this.HttpContext, msisdn), default);
            },
                context,
                null);
        }

        // [HttpPost(nameof(Termination))]
        // public async Task<object> Termination(OperationContextTyped<CustomerLogin> context)
        // {
        //    context.Principal = EasyPrincipal.FromContext(HttpContext);

        // var contractCancellation = await this.customerService.SetTerminationCancellation(context.Unwrap(), default);

        // return contractCancellation;
        // }

        // [HttpPost(nameof(Dismissal))]
        // public async Task<object> Dismissal(OperationContextTyped<CustomerLogin> context)
        // {
        //    context.Principal = EasyPrincipal.FromContext(HttpContext);

        // var contractCancellation = await this.customerService.SetDismissalCancellation(context.Unwrap(), default);

        // return contractCancellation;
        // }
    }
}
