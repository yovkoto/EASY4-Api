namespace Light.Easy.Web.Support.BusinessLogic.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Support.Abstractions;
    using Light.Easy.Web.Support.BusinessLogic.Helpers;
    using Light.Easy.Web.Support.Domain.Config;
    using Light.Easy.Web.Support.Domain.Filter;
    using Light.Easy.Web.Support.Domain.Models;
    using Light.Easy.Web.Support.Domain.Requests;
    using Light.Easy.Web.Support.Domain.Responses;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

    public class TrnManagerService : TmBaseService, ITmBaseService
    {
        private readonly IBrandApiService brandApiService;
        private readonly TrnManagerHelper trnManagerHelper;
        private readonly ILogger<TrnManagerService> logger;
        private readonly IHttpContextAccessor httpContext;
        private readonly string? authToken;
        private readonly ConfigHelper configHelper;

        public TrnManagerService(
            IBrandApiService brandApiService,
            BookingDbContext bookingDbContext,
            TrnManagerHelper trnManagerHelper,
            ILogger<TrnManagerService> logger,
            IHttpContextAccessor httpContext,
            ConfigHelper configHelper)
        {
            this.brandApiService = brandApiService ?? throw new ArgumentNullException(nameof(brandApiService));
            this.trnManagerHelper = trnManagerHelper ?? throw new ArgumentNullException(nameof(trnManagerHelper));
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
            this.httpContext = httpContext ?? throw new ArgumentNullException(nameof(httpContext));
            this.configHelper = configHelper ?? throw new ArgumentNullException(nameof(configHelper));

            this.authToken = this.httpContext.HttpContext?.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            if (string.IsNullOrEmpty(this.authToken))
            {
                this.logger.LogWarning("Authorization token is missing.");
            }
        }

        public async Task<IApiResponse<TransactionModel>> AddNewTransaction(string processId, OrderDTO order)
        {
            var transaction = this.trnManagerHelper.MapToTransactionModel(processId, order);

            // string json = Newtonsoft.Json.JsonConvert.SerializeObject(transaction, Formatting.Indented); // for tests purpose, do not delete

            var response = await this.brandApiService
                .RunAsync<TransactionResponse<TransactionModel>, TransactionModel>(
                    this.PrepareRequest(new AddTransactionRequest(transaction, this.configHelper.GetApiBaseUrl()), this.authToken));

            if (response.Ok)
            {
                this.logger.LogInformation("Transaction processed successfully.");
                return new TransactionResponse<TransactionModel>
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                this.logger.LogError(
                    "Transaction processing failed.\nError: {Error}, \nResponse: {Response}, \nStatus: {Status}, \nStatus Code: {StatusCode}",
                    response.Error.Status, response.Result.Raw, response.Result.Status, response.Result.StatusCode);
                return new TransactionResponse<TransactionModel>
                {
                    Success = false,
                    ErrorMessage = $"Transaction processing failed. Please try again later."
                };
            }
        }

        public async Task<IApiResponse<TransactionModel>> GetTransactionById(string orderId)
        {
            var response = await this.brandApiService
                .RunAsync<TransactionResponse<TransactionModel>, TransactionModel>(
                    this.PrepareRequest(new GetTransactionByIdRequest(orderId, this.configHelper.GetApiBaseUrl()), this.authToken));

            if (response.Ok)
            {
                this.logger.LogInformation("Transaction found for OrderId: {OrderId}", orderId);
                return new TransactionResponse<TransactionModel>
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                this.logger.LogWarning(
                    "Transaction not found. \nOrderId: {OrderId},\nError: {Error}, \nResponse: {Response}, \nStatus: {Status}, \nStatus Code: {StatusCode}",
                    orderId, response.Error.Status, response.Result.Raw, response.Result.Status, response.Result.StatusCode);

                return new TransactionResponse<TransactionModel>
                {
                    Success = false,
                    ErrorMessage = $"Transaction not found. Please try again later."
                };
            }
        }

        public async Task<IApiResponse<TransactionModel>> UpdateExistingTransaction(string processId, OrderDTO order)
        {
            var transaction = this.trnManagerHelper.MapToTransactionModel(processId, order);

            var response = await this.brandApiService
                .RunAsync<TransactionResponse<TransactionModel>, TransactionModel>(
                    this.PrepareRequest(new UpdateTransactionRequest(transaction, this.configHelper.GetApiBaseUrl()), this.authToken));

            if (response.Ok)
            {
                this.logger.LogInformation("Transaction updated successfully.\nOrderId: {OrderId}", transaction.Id.ToString());
                return new TransactionResponse<TransactionModel>
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                this.logger.LogError(
                    "Transaction update failed.\nOrderId: {OrderId}, \nError: {Error}, \nResponse: {Response}, \nStatus: {Status}, \nStatus Code: {StatusCode}",
                    transaction.Id.ToString(), response.Error.Status, response.Result.Raw, response.Result.Status, response.Result.StatusCode);

                return new TransactionResponse<TransactionModel>
                {
                    Success = false,
                    ErrorMessage = $"Transaction update failed. Please try again later."
                };
            }
        }

        public async Task<IApiResponse<TransactionModel>> DeleteTransactionById(string orderId)
        {
            var response = await this.brandApiService
                .RunAsync<TransactionResponse<TransactionModel>, TransactionModel>(
                    this.PrepareRequest(new DeleteTransactionByIdRequest(orderId, this.configHelper.GetApiBaseUrl()), this.authToken));

            if (response.Ok)
            {
                this.logger.LogInformation("Transaction deleted successfully.\nOrderId: {OrderId}", orderId);
                return new TransactionResponse<TransactionModel>()
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                this.logger.LogWarning(
                    "Transaction deletion failed.\nOrderId: {OrderId}, \nError: {Error}, \nResponse: {Response}, \nStatus: {Status}, \nStatus Code: {StatusCode}",
                    orderId, response.Error.Status, response.Result.Raw, response.Result.Status, response.Result.StatusCode);

                return new TransactionResponse<TransactionModel>
                {
                    Success = false,
                    ErrorMessage = "Transaction deletion failed. Please try again later."
                };
            }
        }

        public async Task<IApiResponse<FileModel>> AddTransactionFile(string orderId, FileModel file)
        {
            var response = await this.brandApiService
                .RunAsync<TransactionResponse<FileModel>, FileModel>(
                    this.PrepareRequest(new AddTransactionFileRequest(orderId, file, this.configHelper.GetApiBaseUrl()), this.authToken));

            if (response.Ok)
            {
                this.logger.LogInformation("Transaction file added.\nOrderId: {OrderId},\nFile ID: {FileId}", orderId, file.Id);
                return new TransactionResponse<FileModel>
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                this.logger.LogError(
                    "Failed to add transaction file.\nOrderId: {OrderId}, \nFile ID: {FileId}, \nError: {Error}, \nResponse: {Response}, \nStatus: {Status}, \nStatus Code: {StatusCode}",
                    orderId, file.Id, response.Error.Status, response.Result.Raw, response.Result.Status, response.Result.StatusCode);

                return new TransactionResponse<FileModel>
                {
                    Success = false,
                    ErrorMessage = $"Failed to add transaction file. Please try again later."
                };
            }
        }

        public async Task<IApiResponse<List<TransactionHistoryModel>>> GetTransactionHistoryById(string orderId)
        {
            var response = await this.brandApiService
                .RunAsync<TransactionResponse<List<TransactionHistoryModel>>, List<TransactionHistoryModel>>(
                    this.PrepareRequest(new GetTransactionHistoryByIdRequest(orderId, this.configHelper.GetApiBaseUrl()), this.authToken));

            if (response.Ok && response.Data != null)
            {
                this.logger.LogInformation("Transaction history found for OrderId: {OrderId}", orderId);
                return new TransactionResponse<List<TransactionHistoryModel>>
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                this.logger.LogWarning(
                    "Transaction history not found.\nOrderId: {OrderId}, \nError: {Error}, \nResponse: {Response}, \nStatus: {Status}, \nStatus Code: {StatusCode}",
                    orderId, response.Error.Status, response.Result.Raw, response.Result.Status, response.Result.StatusCode);

                return new TransactionResponse<List<TransactionHistoryModel>>
                {
                    Success = false,
                    ErrorMessage = "Transaction history not found for this order."
                };
            }
        }


        public async Task<IApiResponse<TransactionModel>> AddTransactionHistory(string orderId, TransactionHistoryModel transactionHistory)
        {
            var response = await this.brandApiService
                .RunAsync<TransactionResponse<TransactionModel>, TransactionModel>(
                    this.PrepareRequest(new AddTransactionHistoryByIdRequest(orderId, transactionHistory, this.configHelper.GetApiBaseUrl()), this.authToken));

            if (response.Ok)
            {
                this.logger.LogInformation("Transaction history added successfully.\nOrderId: {OrderId},\nHistory ID: {HistoryId}", orderId, transactionHistory.Id);
                return new TransactionResponse<TransactionModel>
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                this.logger.LogError(
                    "Failed to add transaction history.\nOrderId: {OrderId}, \nHistory ID: {HistoryId}, \nError: {Error}, \nResponse: {Response}, \nStatus: {Status}, \nStatus Code: {StatusCode}",
                    orderId, transactionHistory.Id, response.Error.Status, response.Result.Raw, response.Result.Status, response.Result.StatusCode);

                return new TransactionResponse<TransactionModel>
                {
                    Success = false,
                    ErrorMessage = $"Failed to add transaction history. Please try again later."
                };
            }
        }

        public async Task<IApiResponse<FileModel>> DeleteTransactionFileById(string orderId, string fileId)
        {
            var response = await this.brandApiService
                .RunAsync<TransactionResponse<FileModel>, FileModel>(
                    this.PrepareRequest(new DeleteTransactionFileByIdRequest(orderId, fileId, this.configHelper.GetApiBaseUrl()), this.authToken));

            if (response.Ok)
            {
                this.logger.LogInformation("Transaction file deleted successfully.\nOrderId: {OrderId}", orderId);
                return new TransactionResponse<FileModel>()
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                this.logger.LogWarning(
                    "Transaction file deletion failed.\nOrder ID: {OrderId}, \nError: {Error}, \nResponse: {Response}, \nStatus: {Status}, \nStatus Code: {StatusCode}",
                    orderId, response.Error.Status, response.Result.Raw, response.Result.Status, response.Result.StatusCode);

                return new TransactionResponse<FileModel>
                {
                    Success = false,
                    ErrorMessage = "Transaction file deletion failed. Please try again later."
                };
            }
        }

        public async Task<IApiResponse<TransactionsFilterResponseModel>> Filter(TransactionsFilterModel filter)
        {
            var response = await this.brandApiService
                .RunAsync<TransactionResponse<TransactionsFilterResponseModel>, TransactionsFilterResponseModel>(
                    this.PrepareRequest(new SearchTransactionsRequest(filter, this.configHelper.GetApiBaseUrl()), this.authToken));

            if (response.Ok)
            {
                this.logger.LogInformation("The filter has been applied successfully.");
                return new TransactionResponse<TransactionsFilterResponseModel>()
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                this.logger.LogWarning(
                    "The filter application has failed.\nError: {Error}, \nResponse: {Response}, \nStatus: {Status}, \nStatus Code: {StatusCode}",
                    response.Error.Status, response.Result.Raw, response.Result.Status, response.Result.StatusCode);

                return new TransactionResponse<TransactionsFilterResponseModel>
                {
                    Success = false,
                    ErrorMessage = "The filter application has failed. Please verify the filter criteria and try again."
                };
            }
        }

        public async Task<IApiResponse<List<TransactionModel>>> AddTransactionList(string processId, List<OrderDTO> orders)
        {
            var transactions = new List<TransactionModel>();

            foreach (var order in orders)
            {
                var transaction = this.trnManagerHelper.MapToTransactionModel(processId, order);

                transactions.Add(transaction);
            }

            var wrappedTransactions = new
            {
                Transactions = transactions // Wrap the array inside "Transactions"
            };

            string transactionsToJson = Newtonsoft.Json.JsonConvert.SerializeObject(wrappedTransactions, Formatting.Indented);

            var response = await this.brandApiService
                .RunAsync<TransactionResponse<List<TransactionModel>>, List<TransactionModel>>(
                    this.PrepareRequest(new AddTransactionListRequest(transactionsToJson, this.configHelper.GetApiBaseUrl()), this.authToken));

            if (response.Ok)
            {
                this.logger.LogInformation("Transaction list processed successfully.");
                return new TransactionResponse<List<TransactionModel>>
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                this.logger.LogError(
                    "Transaction list processing failed.\nError: {Error}, \nResponse: {Response}, \nResponse: {Response}, \nStatus: {Status}, \nStatus Code: {StatusCode}",
                    response.Error.Status, response.Result.Raw, response.Result.Raw, response.Result.Status, response.Result.StatusCode);
                return new TransactionResponse<List<TransactionModel>>
                {
                    Success = false,
                    ErrorMessage = $"Transaction list processing failed. Please try again later."
                };
            }
        }
    }
}
