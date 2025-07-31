namespace Light.Easy.Web.Support.Abstractions
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Support.Domain.Filter;
    using Light.Easy.Web.Support.Domain.Models;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface ITrnManagerServiceClient
    {
        Task<IApiResponse<TransactionModel>> GetTransactionById(string transactionId);

        Task<IApiResponse<TransactionModel>> UpdateExistingTransaction(string processId, OrderDTO order);

        Task<IApiResponse<TransactionModel>> DeleteTransactionById(string transactionId);

        Task<IApiResponse<FileModel>> AddTransactionFile(string transactionId, FileModel file);

        Task<IApiResponse<TransactionModel>> AddNewTransaction(string processId, OrderDTO order);

        Task<IApiResponse<List<TransactionHistoryModel>>> GetTransactionHistoryById(string transactionId);

        Task<IApiResponse<TransactionModel>> AddTransactionHistory(Guid transactionId, TransactionHistoryModel orderHistory, string token = "");

        Task<IApiResponse<FileModel>> DeleteTransactionFileById(string transactionId, string fileId);

        Task<IApiResponse<TransactionsFilterResponseModel>> Filter(TransactionsFilterModel filter);

        Task<IApiResponse<List<TransactionModel>>> AddTransactionList(string processId, List<OrderDTO> orders);

        // from Easy 3
        Task<IApiResponse<TransactionModel>> AddNewTransactionFromE3(TransactionModel order);

        Task<IApiResponse<TransactionModel>> UpdateTransactionFromE3(TransactionModel order);
    }
}
