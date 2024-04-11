namespace Light.Easy.Gateway.Api.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Connectivity.Domain.ContractManager;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Log.Domain;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

    // todo: (sm 2024-04-02) disabled since not used => remove

    //[Route("[controller]")]
    //[ApiController]
    //public class TransactionController : ControllerBase
    //{
    //    private readonly IBus bus;
    //    private readonly IContractManager contractManagerService;
    //    private readonly ILogger logger;

    //    public TransactionController(IBus bus, IContractManager contractManagerService, ILogger<TransactionController> logger)
    //    {
    //        this.bus = bus;
    //        this.contractManagerService = contractManagerService;
    //        this.logger = logger;
    //    }

    //    [HttpPost("[action]")]
    //    public async Task<IActionResult> ConfirmContract(OperationContextTyped<List<CreateTransaction>> context)
    //    {
    //        var transactions = context.Model as List<CreateTransaction>;

    //        if (transactions == null)
    //        {
    //            return this.BadRequest();
    //        }

    //        this.logger.LogInformation("ConfirmContract recieved transaction: " + JsonConvert.SerializeObject(transactions));

    //        foreach (var transaction in transactions)
    //        {
    //            LogWebRequest logWebRequest = new LogWebRequest()
    //            {
    //                Container = ContainerContext.Current.Configuration.AppKey,
    //                OperationId = context.Id, // this is actually our usual easy3 processId
    //                ParentId = transaction.OrderId, // ask stefanm CLEARLY this can not be the parent, but lets add it for easy search
    //                Changed = DateTime.Now,
    //                Started = DateTime.Now,
    //                Username = transaction.Username,
    //                Request = JsonConvert.SerializeObject(transaction),
    //            };

    //            // make this better v.g.
    //            var reqBus = this.contractManagerService.Run<CreateTransaction>(transaction, "queue:internal.post.transaction");

    //            await reqBus;

    //            if (reqBus.Exception == null)
    //            {
    //                logWebRequest.Response = reqBus.Status.ToString();
    //            }
    //            else
    //            {
    //                logWebRequest.Response = reqBus.Exception.Message;
    //            }

    //            logWebRequest.Ended = DateTime.Now;

    //            await this.bus.Publish(logWebRequest);
    //        }

    //        return this.Ok();
    //    }

    //    [HttpPost("[action]")]
    //    public async Task<IActionResult> ConfirmContractHistory(OperationContextTyped<PostTransactionHistoryModel> context)
    //    {
    //        var transaction = context.Model as PostTransactionHistoryModel;

    //        if (transaction == null)
    //        {
    //            return this.BadRequest();
    //        }

    //        this.logger.LogInformation("ConfirmContractHistory recieved transaction: " + JsonConvert.SerializeObject(transaction));

    //        LogWebRequest logWebRequest = new LogWebRequest()
    //        {
    //            Container = ContainerContext.Current.Configuration.AppKey,
    //            OperationId = context.Id, // this is actually our usual easy3 processId
    //            ParentId = transaction.OrderID, // ask stefanm CLEARLY this can not be the parent, but lets add it for easy search
    //            Changed = DateTime.Now,
    //            Started = DateTime.Now,
    //            Username = "auto-from-system",
    //            Request = JsonConvert.SerializeObject(transaction),
    //        };

    //        var reqBus = this.contractManagerService.Run<PostTransactionHistoryModel>(transaction, "queue:internal.post.transactionhistory");

    //        await reqBus;

    //        if (reqBus.Exception == null)
    //        {
    //            logWebRequest.Response = reqBus.Status.ToString();
    //        }
    //        else
    //        {
    //            logWebRequest.Response = reqBus.Exception.Message;
    //        }

    //        logWebRequest.Ended = DateTime.Now;

    //        await this.bus.Publish(logWebRequest);
    //        return this.Ok();
    //    }
    //}
}
