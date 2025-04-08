namespace Light.Easy.Web.Support.Api.Controllers.Internal.Tm
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Support.Abstractions;
    using Light.Easy.Web.Support.Domain.Config;
    using Light.Easy.Web.Support.Domain.Filter;
    using Light.Easy.Web.Support.Domain.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    public class DataController : BaseInternalController
    {
        private readonly ILogger<DataController> logger;
        private readonly ITmDataService tmService;
        private readonly ITrnManagerServiceClient trnManagerService;

        public DataController(
            ILogger<DataController> logger,
            ITmDataService tmService,
            ITrnManagerServiceClient trnManagerService)
            : base()
        {
            this.logger = logger;
            this.tmService = tmService;
            this.trnManagerService = trnManagerService;
        }

        [HttpGet]
        [Route("config")]
        public string GetConfiguration()
        {
            return ConfigHelper.ApiBaseUrl;
        }

        [HttpGet]
        [Route("{orderId}")]
        public async Task<IActionResult> Order(Guid orderId) =>
            await EasyWrapper<BaseWrapperResponse>.RunAutoAsync(
                async () =>
                {
                    return BaseWrapperResponse.Ok(await this.tmService.GetOrder(orderId));
                },
                new OperationContext() { Principal = EasyPrincipal.FromContext(this.HttpContext) },
                null);

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetTransactionById(string orderId) =>
            await EasyWrapper<BaseWrapperResponse>.RunAutoAsync(
                async () =>
                {
                    return BaseWrapperResponse.Ok(await this.trnManagerService.GetTransactionById(orderId));
                },
                new OperationContext() { Principal = EasyPrincipal.FromContext(this.HttpContext) },
                null);

        [HttpPut]
        [AllowAnonymous]
        public async Task<IActionResult> UpdateExistingTransaction(string processId, OrderDTO order) =>
            await EasyWrapper<BaseWrapperResponse>.RunAutoAsync(
                async () =>
                {
                    return BaseWrapperResponse.Ok(await this.trnManagerService.UpdateExistingTransaction(processId, order));
                },
                new OperationContext() { Principal = EasyPrincipal.FromContext(this.HttpContext) },
                null);

        [HttpDelete]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteTransactionById(string orderId) =>
           await EasyWrapper<BaseWrapperResponse>.RunAutoAsync(
               async () =>
               {
                   return BaseWrapperResponse.Ok(await this.trnManagerService.DeleteTransactionById(orderId));
               },
               new OperationContext() { Principal = EasyPrincipal.FromContext(this.HttpContext) },
               null);

        [HttpPut]
        [AllowAnonymous]
        public async Task<IActionResult> AddTransactionFile(string orderId, FileModel file) =>
            await EasyWrapper<BaseWrapperResponse>.RunAutoAsync(
                async () =>
                {
                    return BaseWrapperResponse.Ok(await this.trnManagerService.AddTransactionFile(orderId, file));
                },
                new OperationContext() { Principal = EasyPrincipal.FromContext(this.HttpContext) },
                null);

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> AddNewTransaction(string processId, OrderDTO order) =>
            await EasyWrapper<BaseWrapperResponse>.RunAutoAsync(
                async () =>
                {
                    return BaseWrapperResponse.Ok(await this.trnManagerService.AddNewTransaction(processId, order));
                },
                new OperationContext() { Principal = EasyPrincipal.FromContext(this.HttpContext) },
                null);

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetTransactionHistory(string orderId) =>
            await EasyWrapper<BaseWrapperResponse>.RunAutoAsync(
                async () =>
                {
                    return BaseWrapperResponse.Ok(await this.trnManagerService.GetTransactionHistoryById(orderId));
                },
                new OperationContext() { Principal = EasyPrincipal.FromContext(this.HttpContext) },
                null);

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> AddTransactionHistory(string orderId, TransactionHistoryModel transactionHistory) =>
            await EasyWrapper<BaseWrapperResponse>.RunAutoAsync(
                async () =>
                {
                    return BaseWrapperResponse.Ok(await this.trnManagerService.AddTransactionHistory(orderId, transactionHistory));
                },
                new OperationContext() { Principal = EasyPrincipal.FromContext(this.HttpContext) },
                null);

        [HttpDelete]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteTransactionFileById(string orderId, string fileId) =>
           await EasyWrapper<BaseWrapperResponse>.RunAutoAsync(
               async () =>
               {
                   return BaseWrapperResponse.Ok(await this.trnManagerService.DeleteTransactionFileById(orderId, fileId));
               },
               new OperationContext() { Principal = EasyPrincipal.FromContext(this.HttpContext) },
               null);

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SearchTransactions(TransactionsFilterModel filter) =>
            await EasyWrapper<BaseWrapperResponse>.RunAutoAsync(
                async () =>
                {
                    return BaseWrapperResponse.Ok(await this.trnManagerService.Filter(filter));
                },
                new OperationContext() { Principal = EasyPrincipal.FromContext(this.HttpContext) },
                null);

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> AddTransactionList(string processId, List<OrderDTO> orders) =>
            await EasyWrapper<BaseWrapperResponse>.RunAutoAsync(
                async () =>
                {
                    return BaseWrapperResponse.Ok(await this.trnManagerService.AddTransactionList(processId, orders));
                },
                new OperationContext() { Principal = EasyPrincipal.FromContext(this.HttpContext) },
                null);
    }
}
