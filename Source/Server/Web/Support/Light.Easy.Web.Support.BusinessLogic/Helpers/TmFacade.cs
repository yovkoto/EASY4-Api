namespace Light.Easy.Web.Support.BusinessLogic.Helpers
{
    using System;
    using System.Linq;
    using System.Runtime.CompilerServices;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cable.BusinessLogic;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Fibre.Domain.Classes.DTO.External.Responses;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Support.Abstractions;
    using Light.Easy.Web.Support.Domain.Extensions;
    using Light.Easy.Web.Support.Domain.Models;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using CableModel = Light.Easy.Cable.Domain.Model;
    using OteloModel = Light.Easy.Web.Otelo.Domain.Model;

    public class TmFacade : ITmFacade
    {
        private readonly ITrnManagerServiceClient tmServiceClient;
        private readonly ILogger<TmFacade> logger;

        public TmFacade(ITrnManagerServiceClient tmServiceClient, ILogger<TmFacade> logger)
        {
            this.tmServiceClient = tmServiceClient;
            this.logger = logger;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void GuardedExecute(Func<Task> action)
        {
            TmExecutionGuard.GuardedExecute(this.logger, action);
        }

        private async Task UnsafeAddTransactionFile(Guid transactionId, FileModel fileModel)
        {
            await this.tmServiceClient.AddTransactionFile(transactionId.ToString(), fileModel);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void LogProcessingTerminationError(string source, string message)
        {
            this.logger.LogError($"Transaction processing interrupted: {source} : {message}");
        }

        private bool IsProcessValid(string source, ProcessDTO processDto)
        {
            if (processDto == null)
            {
                this.LogProcessingTerminationError(source, "The process is NULL.");
                return false;
            }

            if (processDto.Orders == null)
            {
                this.LogProcessingTerminationError(source, $"Orders NULL for process DTO, process Id: {processDto.Id}");
                return false;
            }

            if (!processDto.Orders.Any())
            {
                this.LogProcessingTerminationError(source, $"No orders found in process DTO, process Id: {processDto.Id}");
                return false;
            }

            return true;
        }

        public void AddTransactionsForProcess(ProcessDTO processDto)
        {
            this.GuardedExecute(async () =>
            {
                if (!this.IsProcessValid(nameof(this.AddTransactionsForProcess), processDto))
                {
                    return;
                }

                // Add orders to TM
                // to do experiment: get processId from p.Id
                // to do experiment: get creator from p.Creator
                foreach (var order in processDto.Orders)
                {
                    //var processId = order.ProcessId.ToString();
                    //var transaction = MappingProfile.MapperInstance.Map<Order, OrderDTO>(order);
                    var processId = processDto.Id.ToString();
                    var customer = processDto.Customer;
                    var transaction = order;
                    transaction.Customer = customer;

                    await this.tmServiceClient.AddNewTransaction(processId, transaction);
                }
            });
        }

        public void UpdateTransactionsForProcess(ProcessDTO processDto)
        {
            this.GuardedExecute(async () =>
            {
                if (!this.IsProcessValid(nameof(this.UpdateTransactionsForProcess), processDto))
                {
                    return;
                }

                // Update orders in TM
                foreach (var order in processDto.Orders)
                {
                    var processId = processDto.Id.ToString();
                    var transaction = order;
                    await this.tmServiceClient.UpdateExistingTransaction(processId, transaction);
                }
            });
        }

        public void AddOrderHistory(OrderHistoryDTO orderHistory, string ktmToken = "")
        {
            this.GuardedExecute(async () =>
            {
                if (orderHistory == null)
                {
                    this.LogProcessingTerminationError(nameof(this.AddOrderHistory), "NULL order history, ignoring.");
                }
                else
                {
                    var dto = new TransactionHistoryModel()
                    {
                        InternalId = orderHistory.Id,
                        InternalChanged = orderHistory.Changed ?? DateTime.UtcNow,
                        Status = ETmStatus.done,
                        Msisdn = string.Empty,
                        Text = orderHistory.Text
                    };

                    await this.tmServiceClient.AddTransactionHistory(orderHistory.OrderId, dto, ktmToken);
                }
            });
        }

        public void AddFile(ProcessDTO processDto, IApiResponse<OteloModel.Document.Document> apiDocumentResponse)
        {
            const string sourceOtelo = $"{nameof(this.AddFile)} for Otelo";

            this.GuardedExecute(async () =>
            {
                if (processDto == null)
                {
                    this.LogProcessingTerminationError(sourceOtelo, "Will not add file, Process DTO is NULL.");
                    return;
                }

                if (apiDocumentResponse == null)
                {
                    this.LogProcessingTerminationError(sourceOtelo, "Will not add file, API response is NULL.");
                    return;
                }

                var data = apiDocumentResponse.Data;

                if (data == null)
                {
                    this.LogProcessingTerminationError(sourceOtelo, $"Will not add file, Data is NULL,\r\n Raw response:\r\n {JsonConvert.SerializeObject(apiDocumentResponse)}");
                    return;
                }

                try
                {
                    var dataDate = data.Date.ToDateTime();

                    var date = dataDate.HasValue
                                ? dataDate.Value
                                : DateTime.UtcNow;

                    var fileModel = new FileModel()
                    {
                        Id = data.Id.ToGuid(),
                        Path = data.Name,
                        Name = data.Name,
                        InternalDateTime = date,
                        InitiateId = string.Empty,
                        ConfirmId = string.Empty,
                        Type = (ETmFileType?)data.Type,
                        Status = ETmStatus.done //Not sure if the status has a significant value
                    };

                    await this.UnsafeAddTransactionFile(processDto.Current.Id, fileModel);
                }
                catch (Exception ex)
                {
                    this.logger.LogError(ex, $"Failed to add transaction file for Otelo,\r\n Raw response:\r\n {JsonConvert.SerializeObject(apiDocumentResponse)}");
                }
            });
        }

        public void AddFile(OrderDTO order, CableModel.Document document)
        {
            const string sourceCable = $"{nameof(this.AddFile)} for Cable";

            this.GuardedExecute(async () =>
            {
                if (order == null)
                {
                    this.LogProcessingTerminationError(sourceCable, "Order is NULL.");
                    return;
                }

                if (document == null)
                {
                    this.LogProcessingTerminationError(sourceCable, "Document is NULL.");
                    return;
                }

                try
                {
                    await this.UnsafeAddTransactionFile(order.Id, new FileModel()
                    {
                        Id = Guid.NewGuid(),
                        Path = document.Filename,
                        Name = document.Filename,
                        InternalDateTime = DateTime.UtcNow,
                        InitiateId = string.Empty,
                        ConfirmId = string.Empty,
                        Type = CableOrderHelper.GetTypeFromFileName(document.Filename),
                        Status = ETmStatus.done,
                    });
                }
                catch (Exception ex)
                {
                    this.logger.LogError(ex, $"Failed to add transaction file for Cable.\r\n Raw response:\r\n {JsonConvert.SerializeObject(document)}");
                }
            });
        }

        public void AddFile(OrderDTO order, ActivationOrderPrintResponseRaw activationOrderPrintResponseRaw)
        {
            const string sourceFibre = $"{nameof(this.AddFile)} for Fibre";

            this.GuardedExecute(async () =>
            {
                if (order == null)
                {
                    this.LogProcessingTerminationError(sourceFibre, "Order is NULL.");
                    return;
                }

                if (activationOrderPrintResponseRaw == null)
                {
                    this.LogProcessingTerminationError(sourceFibre, $"{nameof(activationOrderPrintResponseRaw)} is NULL.");
                    return;
                }

                try
                {
                    await this.UnsafeAddTransactionFile(order.Id, new FileModel()
                    {
                        Id = Guid.NewGuid(),
                        Path = activationOrderPrintResponseRaw.PdfName ?? "",
                        Name = activationOrderPrintResponseRaw.PdfName ?? "",
                        InternalDateTime = DateTime.UtcNow,
                        InitiateId = string.Empty,
                        ConfirmId = string.Empty,
                        Type = ETmFileType.contract,
                        Status = ETmStatus.done,
                    });
                }
                catch (Exception ex)
                {
                    this.logger.LogError(ex, $"Failed to add transaction file for Fibre.\r\n Raw response:\r\n {JsonConvert.SerializeObject(activationOrderPrintResponseRaw)}");
                }
            });
        }
    }
}
