namespace Light.Easy.Web.Support.BusinessLogic.Services
{
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Web.Extensions;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.EPM.DataAccess;
    using Light.Easy.Web.Support.Abstractions;
    using Light.Easy.Web.Support.BusinessLogic.Helpers;
    using Light.Easy.Web.Support.Domain.Filter;
    using Light.Easy.Web.Support.Domain.Models;
    using Light.Easy.Web.Support.Domain.Requests;
    using Light.Easy.Web.Support.Domain.Responses;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Threading.Tasks;

    public class TrnManagerServiceClient : BaseClient, ITrnManagerServiceClient
    {
        private readonly IBrandApiService brandApiService;
        private readonly TrnManagerHelper trnManagerHelper;
        private readonly ILogger<TrnManagerServiceClient> logger;
        private readonly IHttpContextAccessor httpContextAccessor;

        private string AuthToken => EasyPrincipal.GetTokenValueFromContextAccessor(this.httpContextAccessor);

        private string VoId => this.httpContextAccessor.HttpContext.User.Identity.Name;

        public TrnManagerServiceClient(
            IBrandApiService brandApiService,
            BookingDbContext bookingDbContext,
            TrnManagerHelper trnManagerHelper,
            ILogger<TrnManagerServiceClient> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            this.brandApiService = brandApiService ?? throw new ArgumentNullException(nameof(brandApiService));
            this.trnManagerHelper = trnManagerHelper ?? throw new ArgumentNullException(nameof(trnManagerHelper));
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
            this.httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private TransactionResponse<TResponse> HandleFailedRequest<TResponse, TRequest>(IApiResponse<TResponse> response, string logMessage, string errorMessage, TRequest requestDto = default!)
            where TResponse : class, new()
        {

            var sb = new StringBuilder(logMessage);
            sb.AppendLine();
            sb.AppendLine($"Container: {ContainerContext.Current?.Configuration?.AppKey}");
            sb.AppendLine($"Error: {response.Error.Status}");
            sb.AppendLine($"Response: {response.Result.Raw}");
            sb.AppendLine($"Status: {response.Result.Status}");

            if (requestDto != null)
            {
                sb.AppendLine("Order DTO:");
                sb.AppendLine(JsonConvert.SerializeObject(requestDto, Formatting.Indented));
            }

            sb.AppendLine($"Request:");
            sb.AppendLine($"{response.Result?.Request?.SerializeData()}");
            //sb.AppendLine("Stack trace:");
            //sb.AppendLine(Environment.StackTrace);

            this.logger.LogError(sb.ToString());

            return new TransactionResponse<TResponse>
            {
                Success = false,
                ErrorMessage = errorMessage
            };
        }

        private TransactionModel GetTransactionModel(string processId, OrderDTO order)
        {
            order.Creator = this.VoId;

            return this.trnManagerHelper.MapToTransactionModel(processId, order);
        }

        public async Task<IApiResponse<TransactionModel>> AddNewTransaction(string processId, OrderDTO order)
        {
            var transaction = this.GetTransactionModel(processId, order);

            // string json = Newtonsoft.Json.JsonConvert.SerializeObject(transaction, Formatting.Indented); // for tests purpose, do not delete

            var response = await this.brandApiService
                .RunAsync<TransactionResponse<TransactionModel>, TransactionModel>(
                    this.PrepareRequest(new AddTransactionRequest(transaction), this.AuthToken));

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
                return this.HandleFailedRequest(response, "Transaction processing failed.", "Transaction processing failed. Please try again later.", order);
            }
        }

        public async Task<IApiResponse<TransactionModel>> AddNewTransactionFromE3(TransactionModel order)
        {
            // string json = Newtonsoft.Json.JsonConvert.SerializeObject(order, Formatting.Indented); // for tests purpose, do not delete

            var response = await this.brandApiService
                .RunAsync<TransactionResponse<TransactionModel>, TransactionModel>(
                    this.PrepareRequest(new AddTransactionRequest(order), this.AuthToken));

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
                return this.HandleFailedRequest(response, "Transaction processing failed.", "Transaction processing failed. Please try again later.", order);
            }
        }

        public async Task<IApiResponse<TransactionModel>> UpdateTransactionFromE3(TransactionModel transaction)
        {
            var response = await this.brandApiService
                .RunAsync<TransactionResponse<TransactionModel>, TransactionModel>(
                    this.PrepareRequest(new UpdateTransactionRequest(transaction), this.AuthToken));

            if (response.Ok)
            {
                this.logger.LogInformation($"Transaction updated successfully.\nOrderId: {transaction.OrderId.ToString()}");
                return new TransactionResponse<TransactionModel>
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                var logError = $"Transaction update failed.\nOrderId: {transaction.OrderId.ToString()}";
                return this.HandleFailedRequest(response, logError, "Transaction update failed. Please try again later.", transaction);
            }
        }

        public async Task<IApiResponse<TransactionModel>> GetTransactionById(string orderId)
        {
            var response = await this.brandApiService
                .RunAsync<TransactionResponse<TransactionModel>, TransactionModel>(
                    this.PrepareRequest(new GetTransactionByIdRequest(orderId), this.AuthToken));

            if (response.Ok)
            {
                this.logger.LogInformation($"Transaction found for OrderId: {orderId}");
                return new TransactionResponse<TransactionModel>
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                var logError = $"Transaction not found. \nOrderId: {orderId}";
                return this.HandleFailedRequest(response, logError, "Transaction not found. Please try again later.", orderId);
            }
        }

        public async Task<IApiResponse<TransactionModel>> UpdateExistingTransaction(string processId, OrderDTO order)
        {
            var transaction = this.GetTransactionModel(processId, order);

            var response = await this.brandApiService
                .RunAsync<TransactionResponse<TransactionModel>, TransactionModel>(
                    this.PrepareRequest(new UpdateTransactionRequest(transaction), this.AuthToken));

            if (response.Ok)
            {
                this.logger.LogInformation($"Transaction updated successfully.\nOrderId: {transaction.OrderId.ToString()}");
                return new TransactionResponse<TransactionModel>
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                var logError = $"Transaction update failed.\nOrderId: {transaction.OrderId.ToString()}";
                return this.HandleFailedRequest(response, logError, "Transaction update failed. Please try again later.", order);
            }
        }

        public async Task<IApiResponse<TransactionModel>> DeleteTransactionById(string orderId)
        {
            var response = await this.brandApiService
                .RunAsync<TransactionResponse<TransactionModel>, TransactionModel>(
                    this.PrepareRequest(new DeleteTransactionByIdRequest(orderId), this.AuthToken));

            if (response.Ok)
            {
                this.logger.LogInformation($"Transaction deleted successfully.\nOrderId: {orderId}");
                return new TransactionResponse<TransactionModel>()
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                var logError = $"Transaction deletion failed.\nOrderId: {orderId}";
                return this.HandleFailedRequest(response, logError, "Transaction deletion failed. Please try again later.", orderId);
            }
        }

        public async Task<IApiResponse<FileModel>> AddTransactionFile(string orderId, FileModel file)
        {
            var response = await this.brandApiService
                .RunAsync<TransactionResponse<FileModel>, FileModel>(
                    this.PrepareRequest(new AddTransactionFileRequest(orderId, file), this.AuthToken));

            if (response.Ok)
            {
                this.logger.LogInformation($"Transaction file added.\nOrderId: {orderId},\nFile ID: {file.Id}");
                return new TransactionResponse<FileModel>
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                //throw new Exception($"Failed to add transaction file.\\nOrderId: {orderId}, \\nFile ID: {file.Id}, \\r\\n Raw response:\\r\\n {JsonConvert.SerializeObject(file)}");
                var logError = $"Failed to add transaction file.\nOrderId: {orderId}, \nFile ID: {file.Id}, \r\n Raw response:\r\n {JsonConvert.SerializeObject(file)}";

                return this.HandleFailedRequest(response, logError, "Failed to add transaction file. Please try again later.", file);
            }
        }

        public async Task<IApiResponse<List<TransactionHistoryModel>>> GetTransactionHistoryById(string orderId)
        {
            var response = await this.brandApiService
                .RunAsync<TransactionResponse<List<TransactionHistoryModel>>, List<TransactionHistoryModel>>(
                    this.PrepareRequest(new GetTransactionHistoryByIdRequest(orderId), this.AuthToken));

            if (response.Ok && response.Data != null)
            {
                this.logger.LogInformation($"Transaction history found for OrderId: {orderId}");
                return new TransactionResponse<List<TransactionHistoryModel>>
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                var logError = $"Transaction history not found.\nOrderId: {orderId}";
                return this.HandleFailedRequest(response, logError, "Transaction history not found for this order.", orderId);
            }
        }

        public async Task<IApiResponse<TransactionModel>> AddTransactionHistory(Guid orderId, TransactionHistoryModel transactionHistory, string token = "")
        {
            if (string.IsNullOrEmpty(token))
            {
                this.logger.LogInformation("Attempting to extract token from HTTP Headers.");
                token = this.AuthToken;
            }
            else
            {
                const int maxTokenLoggedLen = 10;
                var tokenLen = token.Length;
                var logToken = tokenLen > maxTokenLoggedLen ? token.Substring(0, maxTokenLoggedLen) : token;

                this.logger.LogInformation($"Explicit token supplied: \"{logToken}\"");
            }

            var response = await this.brandApiService
                .RunAsync<TransactionResponse<TransactionModel>, TransactionModel>(
                    this.PrepareRequest(new AddTransactionHistoryByIdRequest(orderId, transactionHistory), token));

            if (response.Ok)
            {
                this.logger.LogInformation($"Transaction history added successfully.\nOrderId: {orderId},\nHistory ID: {transactionHistory.Id}");
                return new TransactionResponse<TransactionModel>
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                var logError = $"Failed to add transaction history.\nOrderId: {orderId}, \nHistory ID: {transactionHistory.Id}";
                return this.HandleFailedRequest(response, logError, "Failed to add transaction history. Please try again later.", transactionHistory);
            }
        }

        public async Task<IApiResponse<FileModel>> DeleteTransactionFileById(string orderId, string fileId)
        {
            var response = await this.brandApiService
                .RunAsync<TransactionResponse<FileModel>, FileModel>(
                    this.PrepareRequest(new DeleteTransactionFileByIdRequest(orderId, fileId), this.AuthToken));

            if (response.Ok)
            {
                this.logger.LogInformation($"Transaction file deleted successfully.\nOrderId: {orderId}");
                return new TransactionResponse<FileModel>()
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                var logError = $"Transaction file deletion failed.\nOrder ID: {orderId}";
                return this.HandleFailedRequest(response, logError, "Transaction file deletion failed. Please try again later.", fileId);
            }
        }

        public async Task<IApiResponse<TransactionsFilterResponseModel>> Filter(TransactionsFilterModel filter)
        {
            var response = await this.brandApiService
                .RunAsync<TransactionResponse<TransactionsFilterResponseModel>, TransactionsFilterResponseModel>(
                    this.PrepareRequest(new SearchTransactionsRequest(filter), this.AuthToken));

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
                return this.HandleFailedRequest(response, "The filter application has failed.", "The filter application has failed. Please verify the filter criteria and try again.", filter);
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
                    this.PrepareRequest(new AddTransactionListRequest(transactionsToJson), this.AuthToken));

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
                return this.HandleFailedRequest(response, "Transaction list processing failed.", "Transaction list processing failed. Please try again later.", orders);
            }
        }

        public static void InjectDependencies(IServiceCollection services)
        {
            services.AddTransient<ITrnManagerServiceClient, TrnManagerServiceClient>()
                    .AddTransient<ITmFacade, TmFacade>()
                    .AddTransient<TrnManagerHelper>()
                    .AddTransient<BaseClient>()
                    .AddTransient<IAccountRepository, AccountRepository>()
                    .AddSqlServerDb<EpmDbContext, EpmDbContext>()
                    .AddSqlServerDb<AmDbContext, AmDbContext>();
        }
    }
}
