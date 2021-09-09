namespace Light.Easy.Web.Gateway.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Connectivity.Domain.ContractManager;
    using Light.Easy.Domain.Security;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    [Route("[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly IBus bus;
        private readonly IContractManager contractManagerService;
        private readonly ILogger logger;

        public TransactionController(IBus bus, IContractManager contractManagerService, ILogger<TransactionController> logger)
        {
            this.bus = bus;
            this.contractManagerService = contractManagerService;
            this.logger = logger;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> ConfirmContract(OperationContextTyped<CreateTransaction> context)
        {
            var transaction = context.model as CreateTransaction;


            if (transaction == null)
            {
                return BadRequest();
            }

            this.logger.LogInformation("ConfirmContract recieved transaction: " + System.Text.Json.JsonSerializer.Serialize(transaction));

            await this.contractManagerService.Run<CreateTransaction>(transaction, "queue:internal.post.transaction");

            return Ok();
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> ConfirmContractHistory(OperationContextTyped<PostTransactionHistoryModel> context)
        {
            var transaction = context.model as PostTransactionHistoryModel;


            if (transaction == null)
            {
                return BadRequest();
            }

            await this.contractManagerService.Run<PostTransactionHistoryModel>(transaction, "queue:internal.post.transactionhistory");

            return Ok();
        }
    } 
}
