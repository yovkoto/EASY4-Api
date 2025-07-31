namespace Light.Easy.Web.Support.Api.Controllers.Internal.Tm
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Web.Support.Abstractions;
    using Light.Easy.Web.Support.Domain.Models;
    using Light.Easy.Web.Support.Domain.Responses;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Newtonsoft.Json;

    [ApiController]
    [Route("api/[controller]")]
    public class E3DataController : BaseInternalController
    {
        private readonly ITmFacade _tmFacade;
        private readonly ITrnManagerServiceClient _tmServiceClient;

        public E3DataController(ITmFacade tmFacade, ITrnManagerServiceClient trnManagerService)
        {
            this._tmFacade = tmFacade ?? throw new ArgumentNullException(nameof(tmFacade));
            this._tmServiceClient = trnManagerService ?? throw new ArgumentNullException(nameof(trnManagerService));
        }

        [HttpPost("receive")]
        [AllowAnonymous]
        public async Task<IActionResult> ReceiveProcessAsync([FromBody] TransactionModel order) =>
            await EasyWrapper<BaseWrapperResponse>.RunAutoAsync(
                async () =>
                {
                    if (order == null)
                    {
                        throw new ArgumentException("Invalid process payload");
                    }

                    var processJson = JsonConvert.SerializeObject(order, Formatting.Indented);

                    var apiResponse = await this._tmServiceClient.GetTransactionById(order.OrderId.ToString());
                    var typedResponse = apiResponse as TransactionResponse<TransactionModel>;

                    if (typedResponse?.Success == true && typedResponse.Data != null)
                    {
                        this._tmFacade.UpdateTransactionsFromE3(order);
                    }
                    else
                    {
                        this._tmFacade.AddTransactionsFromE3(order);
                    }

                    return BaseWrapperResponse.Ok(new
                    {
                        message = "Process handled successfully",
                        processId = order.OrderId
                    });
                },
                new OperationContext { Principal = EasyPrincipal.FromContext(this.HttpContext) },
                null);
    }
}
