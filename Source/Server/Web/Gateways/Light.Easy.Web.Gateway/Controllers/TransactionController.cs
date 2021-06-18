namespace Light.Easy.Web.Gateway.Controllers
{
    using Light.Easy.Connectivity.Domain.ContractManager;
    using Light.Easy.Domain.Security;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [Route("[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly IBus bus;

        public TransactionController(IBus bus)
        {
            this.bus = bus;
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmContract(OperationContextTyped<CreateTransaction> context)
        {
            var transaction = context.Model as CreateTransaction;

            await this.bus.Publish<CreateTransaction>(transaction);

            return Ok();
        }
    }
}
