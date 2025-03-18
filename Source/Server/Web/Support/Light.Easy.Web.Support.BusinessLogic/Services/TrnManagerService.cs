namespace Light.Easy.Web.Support.BusinessLogic.Services
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Support.Abstractions;
    using Light.Easy.Web.Support.BusinessLogic.Helpers;
    using Light.Easy.Web.Support.Domain.Filter;
    using Light.Easy.Web.Support.Domain.Models;
    using Light.Easy.Web.Support.Domain.Requests;
    using Light.Easy.Web.Support.Domain.Responses;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

    public class TrnManagerService : ITmBaseService
    {
        private readonly IBrandApiService brandApiService;
        private readonly TrnManagerHelper trnManagerHelper;
        private readonly ILogger<TrnManagerService> logger;

        public TrnManagerService(
            IBrandApiService brandApiService,
            BookingDbContext bookingDbContext,
            TrnManagerHelper trnManagerHelper,
            ILogger<TrnManagerService> logger)
        {
            this.brandApiService = brandApiService ?? throw new ArgumentNullException(nameof(brandApiService));
            this.trnManagerHelper = trnManagerHelper ?? throw new ArgumentNullException(nameof(trnManagerHelper));
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<IApiResponse<TransactionModel>> AddNewTransaction(OrderDTO order)
        {
            var transaction = this.trnManagerHelper.MapToTransactionModel(order);

            //TransactionModel testTran = new TransactionModel
            //{
            //    Id = Guid.NewGuid(),
            //    ProcessId = "79b060b7-4967-4773-9b9e-a89fcb7a19bb",
            //    //OrderId = Guid.NewGuid(),
            //    Brand = "vf",
            //    Imei = "ThisIsConfigImei",
            //    MSISDN = "0173 8520029",
            //    TransactionTypeName = "vf bookService",
            //    TransDateTime = "2023-11-07T09:09:51.033",
            //    LastUpdateDateTime = "2023-11-07T09:09:51.033",
            //    ContractId = "108559607",
            //    ConvergedCounter = 0,
            //    Activity = "nba-0",
            //    Status = "done",
            //    Market = "1",
            //    ProductMarket = "Prepaid",
            //    TransactionType = "bookService",
            //    //SimType = "electric",
            //    Stack = "mobile",
            //    Dealer = new DealerModel
            //    {
            //        Id = string.Empty,
            //        Username = string.Empty,
            //        Vpkn = string.Empty,
            //        Fnvoid = string.Empty,
            //        UnitySalesId = string.Empty,
            //        Rmsid = string.Empty,
            //        Void = string.Empty,
            //    },
            //    Customer = new CustomerModel
            //    {
            //        Id = "40d2a6d5-bb3a-46d8-952e-565cdb06a171",
            //        Salutation = "Herr",
            //        FirstName = "Armin",
            //        Surname = "Heddenhausen",
            //        Address = new AddressModel
            //        {
            //            Id = "string",
            //            District = "R-12312",
            //            Zip = "40549",
            //            City = "Düsseldorf",
            //            Street = "Ferdinand-Braun-Platz",
            //            HouseNumber = "126",
            //            HouseNumberExtra = "B"
            //        },
            //        DeliveryAddress = new AddressModel
            //        {
            //            Id = "string",
            //            District = "R-12312",
            //            Zip = "40549",
            //            City = "Düsseldorf",
            //            Street = "Ferdinand-Braun-Platz",
            //            HouseNumber = "126",
            //            HouseNumberExtra = "B"
            //        },
            //        InstallationAddress = new AddressModel
            //        {
            //            Id = string.Empty,
            //            District = "R-12312",
            //            Zip = "40549",
            //            City = "Düsseldorf",
            //            Street = "Ferdinand-Braun-Platz",
            //            HouseNumber = "126",
            //            HouseNumberExtra = "B"
            //        },
            //        PaymentAddress = new AddressModel
            //        {
            //            Id = string.Empty,
            //            District = string.Empty,
            //            Zip = string.Empty,
            //            City = string.Empty,
            //            Street = string.Empty,
            //            HouseNumber = string.Empty,
            //            HouseNumberExtra = string.Empty
            //        }
            //    },
            //    Basket = new List<ProductModel>
            //    {
            //        new ProductModel
            //        {
            //            Id = string.Empty,
            //            ParentId = string.Empty,
            //            Name = string.Empty,
            //            Value = string.Empty,
            //            ConditionValue = string.Empty,
            //            Type = "Product"
            //        }
            //    },
            //    TransactionHistory = new List<TransactionHistoryModel>
            //    {
            //        new TransactionHistoryModel
            //        {
            //            Id = string.Empty,
            //            Changed = "2019-08-24T14:15:22Z",
            //            Msisdn = string.Empty,
            //            Text = string.Empty,
            //            Status = "done"
            //        }
            //    },
            //    TransactionConfig = new List<TransactionConfig>
            //    {
            //        new TransactionConfig
            //        {
            //            Id = 0,
            //            Msisdn = string.Empty,
            //            Imei = string.Empty,
            //            Sim = string.Empty,
            //            Network = string.Empty,
            //            Provider = string.Empty,
            //        }
            //    },
            //    Files = new List<FileModel>
            //    {
            //        new FileModel
            //        {
            //            Id = "497f6eca-6276-4993-bfeb-53cbbbba6f08",
            //            Path = string.Empty,
            //            Name = string.Empty,
            //            DateTime = "2019-08-24T14:15:22Z",
            //            InitiateId = string.Empty,
            //            ConfirmId = string.Empty,
            //            Type = "Contract",
            //            Status = "done"
            //        }
            //    }
            //};

           // string json = Newtonsoft.Json.JsonConvert.SerializeObject(transaction, Formatting.Indented);

            var response = await this.brandApiService.RunAsync<TransactionResponse<TransactionModel>, TransactionModel>(new AddTransactionRequest(transaction));

            if (response.Ok)
            {
                this.logger.LogInformation("Transaction processed successfully at {Time}.", DateTime.UtcNow);
                return new TransactionResponse<TransactionModel>
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                this.logger.LogError(
                    "Transaction processing failed. \nDateTime: {Time}. \nError: {Error}, \nResponse: {Response}, \nStatus: {Status}, \nStatus Code: {StatusCode}",
                    DateTime.UtcNow, response.Error.Status, response.Result.Raw, response.Result.Status, response.Result.StatusCode);
                return new TransactionResponse<TransactionModel>
                {
                    Success = false,
                    ErrorMessage = $"Transaction processing failed. Please try again later."
                };
            }
        }

        public async Task<IApiResponse<TransactionModel>> GetTransactionById(string orderId)
        {
            var response = await this.brandApiService.RunAsync<TransactionResponse<TransactionModel>, TransactionModel>(new GetTransactionByIdRequest(orderId));

            if (response.Ok)
            {
                this.logger.LogInformation("Transaction found for Order ID: {OrderId}, DateTime: {Time}", orderId, DateTime.UtcNow);
                return new TransactionResponse<TransactionModel>
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                this.logger.LogWarning(
                    "Transaction not found. \nOrder ID: {OrderId},\nDateTime: {Time}, \nError: {Error}, \nResponse: {Response}, \nStatus: {Status}, \nStatus Code: {StatusCode}",
                    orderId, DateTime.UtcNow, response.Error.Status, response.Result.Raw, response.Result.Status, response.Result.StatusCode);

                return new TransactionResponse<TransactionModel>
                {
                    Success = false,
                    ErrorMessage = $"Transaction not found. Please try again later."
                };
            }
        }

        public async Task<IApiResponse<TransactionModel>> UpdateExistingTransaction(OrderDTO order)
        {
            var transaction = this.trnManagerHelper.MapToTransactionModel(order);

            var response = await this.brandApiService.RunAsync<TransactionResponse<TransactionModel>, TransactionModel>(new UpdateTransactionRequest(transaction));

            if (response.Ok)
            {
                this.logger.LogInformation("Transaction updated successfully at {Time}. Order ID: {OrderId}", DateTime.UtcNow, transaction.Id.ToString());
                return new TransactionResponse<TransactionModel>
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                this.logger.LogError(
                    "Transaction update failed. \nDateTime: {Time}. \nOrder ID: {OrderId}, \nError: {Error}, \nResponse: {Response}, \nStatus: {Status}, \nStatus Code: {StatusCode}",
                    DateTime.UtcNow, transaction.Id.ToString(), response.Error.Status, response.Result.Raw, response.Result.Status, response.Result.StatusCode);

                return new TransactionResponse<TransactionModel>
                {
                    Success = false,
                    ErrorMessage = $"Transaction update failed. Please try again later."
                };
            }
        }

        public async Task<IApiResponse<TransactionModel>> DeleteTransactionById(string orderId)
        {
            var response = await this.brandApiService.RunAsync<TransactionResponse<TransactionModel>, TransactionModel>(new DeleteTransactionByIdRequest(orderId));

            if (response.Ok)
            {
                this.logger.LogInformation("Transaction deleted successfully at {Time}. Order ID: {OrderId}", DateTime.UtcNow, orderId);
                return new TransactionResponse<TransactionModel>()
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                this.logger.LogWarning(
                    "Transaction deletion failed. \nDateTime: {Time}, \nOrder ID: {OrderId}, \nError: {Error}, \nResponse: {Response}, \nStatus: {Status}, \nStatus Code: {StatusCode}",
                    DateTime.UtcNow, orderId, response.Error.Status, response.Result.Raw, response.Result.Status, response.Result.StatusCode);

                return new TransactionResponse<TransactionModel>
                {
                    Success = false,
                    ErrorMessage = "Transaction deletion failed. Please try again later."
                };
            }
        }

        public async Task<IApiResponse<FileModel>> AddTransactionFile(string orderId, FileModel file)
        {
            var response = await this.brandApiService.RunAsync<TransactionResponse<FileModel>, FileModel>(new AddTransactionFileRequest(orderId, file));

            if (response.Ok)
            {
                this.logger.LogInformation("Transaction file added at {Time}. Order ID: {OrderId}, File ID: {FileId}", DateTime.UtcNow, orderId, file.Id);
                return new TransactionResponse<FileModel>
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                this.logger.LogError(
                    "Failed to add transaction file. \nDateTime: {Time}, \nOrder ID: {OrderId}, \nFile ID: {FileId}, \nError: {Error}, \nResponse: {Response}, \nStatus: {Status}, \nStatus Code: {StatusCode}",
                    DateTime.UtcNow, orderId, file.Id, response.Error.Status, response.Result.Raw, response.Result.Status, response.Result.StatusCode);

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
                    new GetTransactionHistoryByIdRequest(orderId));

            if (response.Ok && response.Data != null)
            {
                this.logger.LogInformation("Transaction history found for Order ID: {OrderId}, DateTime: {Time}", orderId, DateTime.UtcNow);
                return new TransactionResponse<List<TransactionHistoryModel>>
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                this.logger.LogWarning(
                    "Transaction history not found. \nDateTime: {Time}, \nOrder ID: {OrderId}, \nError: {Error}, \nResponse: {Response}, \nStatus: {Status}, \nStatus Code: {StatusCode}",
                    DateTime.UtcNow, orderId, response.Error.Status, response.Result.Raw, response.Result.Status, response.Result.StatusCode);

                return new TransactionResponse<List<TransactionHistoryModel>>
                {
                    Success = false,
                    ErrorMessage = "Transaction history not found for this order."
                };
            }
        }


        public async Task<IApiResponse<TransactionModel>> AddTransactionHistory(string orderId, TransactionHistoryModel transactionHistory)
        {
            var response = await this.brandApiService.RunAsync<TransactionResponse<TransactionModel>, TransactionModel>(new AddTransactionHistoryByIdRequest(orderId, transactionHistory));

            if (response.Ok)
            {
                this.logger.LogInformation("Transaction history added at {Time}. Order ID: {OrderId}, History ID: {HistoryId}", DateTime.Now, orderId, transactionHistory.Id);
                return new TransactionResponse<TransactionModel>
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                this.logger.LogError(
                    "Failed to add transaction history. \nDateTime: {Time}, \nOrder ID: {OrderId}, \nHistory ID: {HistoryId}, \nError: {Error}, \nResponse: {Response}, \nStatus: {Status}, \nStatus Code: {StatusCode}",
                    DateTime.UtcNow, orderId, transactionHistory.Id, response.Error.Status, response.Result.Raw, response.Result.Status, response.Result.StatusCode);

                return new TransactionResponse<TransactionModel>
                {
                    Success = false,
                    ErrorMessage = $"Failed to add transaction history. Please try again later."
                };
            }
        }

        public async Task<IApiResponse<FileModel>> DeleteTransactionFileById(string orderId, string fileId)
        {
            var response = await this.brandApiService.RunAsync<TransactionResponse<FileModel>, FileModel>(new DeleteTransactionFileByIdRequest(orderId, fileId));

            if (response.Ok)
            {
                this.logger.LogInformation("Transaction file deleted successfully at {Time}. Order ID: {OrderId}", DateTime.UtcNow, orderId);
                return new TransactionResponse<FileModel>()
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                this.logger.LogWarning(
                    "Transaction file deletion failed. \nDateTime: {Time}. \nOrder ID: {OrderId}, \nError: {Error}, \nResponse: {Response}, \nStatus: {Status}, \nStatus Code: {StatusCode}",
                    DateTime.UtcNow, orderId, response.Error.Status, response.Result.Raw, response.Result.Status, response.Result.StatusCode);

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
                .RunAsync<TransactionResponse<TransactionsFilterResponseModel>, TransactionsFilterResponseModel>(new SearchTransactionsRequest(filter));

            if (response.Ok)
            {
                this.logger.LogInformation("The filter has been applied successfully at {Time}.", DateTime.UtcNow);
                return new TransactionResponse<TransactionsFilterResponseModel>()
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                this.logger.LogWarning(
                    "The filter application has failed. \nDateTime: {Time}. \nError: {Error}, \nResponse: {Response}, \nStatus: {Status}, \nStatus Code: {StatusCode}",
                    DateTime.UtcNow, response.Error.Status, response.Result.Raw, response.Result.Status, response.Result.StatusCode);

                return new TransactionResponse<TransactionsFilterResponseModel>
                {
                    Success = false,
                    ErrorMessage = "The filter application has failed. Please verify the filter criteria and try again."
                };
            }
        }

        public async Task<IApiResponse<List<TransactionModel>>> AddTransactionList(List<OrderDTO> orders)
        {
            var transactions = new List<TransactionModel>();

            foreach (var order in orders)
            {
                var transaction = this.trnManagerHelper.MapToTransactionModel(order);

                transactions.Add(transaction);
            }

            var wrappedTransactions = new
            {
                Transactions = transactions // Wrap the array inside "Transactions"
            };

            string transactionsToJson = Newtonsoft.Json.JsonConvert.SerializeObject(wrappedTransactions, Formatting.Indented);

            var response = await this.brandApiService.RunAsync<TransactionResponse<List<TransactionModel>>, List<TransactionModel>>(new AddTransactionListRequest(transactionsToJson));

            if (response.Ok)
            {
                this.logger.LogInformation("Transaction list processed successfully at {Time}.", DateTime.UtcNow);
                return new TransactionResponse<List<TransactionModel>>
                {
                    Success = true,
                    Data = response.Data
                };
            }
            else
            {
                this.logger.LogError(
                    "Transaction list processing failed. \nDateTime: {Time}. \nError: {Error}, \nResponse: {Response}, \nResponse: {Response}, \nStatus: {Status}, \nStatus Code: {StatusCode}",
                    DateTime.UtcNow, response.Error.Status, response.Result.Raw, response.Result.Raw, response.Result.Status, response.Result.StatusCode);
                return new TransactionResponse<List<TransactionModel>>
                {
                    Success = false,
                    ErrorMessage = $"Transaction list processing failed. Please try again later."
                };
            }
        }

        public async Task AddProcess(ProcessDTO process)
        {
        }

        public async Task DeleteHistory(string orderHistoryId)
        {
        }

        public async Task AddDocument(DocumentDTO document)
        {
        }

        public async Task DeleteDocument(string documentId)
        {
        }
    }
}
