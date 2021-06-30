namespace Light.Easy.Web.Gateway.Controllers
{
    using Light.Easy.Brand.Abstractions;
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
        private readonly IContractManager contractManagerService;

        public TransactionController(IBus bus, 
            IContractManager contractManagerService)
        {
            this.bus = bus;
            this.contractManagerService = contractManagerService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> ConfirmContract(OperationContextTyped<CreateTransaction> context)
        {
            var transaction = context.model as CreateTransaction;

            if (transaction == null)
            {
                return BadRequest();
            }

            await this.contractManagerService.Run<CreateTransaction>(transaction);

            //var endpoint = await this.bus.GetSendEndpoint(new System.Uri("queue:internal.post.transaction"));
            //await endpoint.Send(transaction);
            return Ok();
        }


        [HttpPost("history")]
        public async Task<IActionResult> PostTransactionHistory(OperationContextTyped<PostTransactionHistoryModel> context)
        {
            var transactionHistory = context.Model as PostTransactionHistoryModel;

            if (transactionHistory == null)
            {
                return BadRequest();
            }

            await this.bus.Publish<PostTransactionHistoryModel>(transactionHistory);

            return Ok();
        }
    }
}
