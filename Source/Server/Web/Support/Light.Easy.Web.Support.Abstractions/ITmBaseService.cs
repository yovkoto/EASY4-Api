namespace Light.Easy.Web.Support.Abstractions
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Support.Domain.Filter;
    using Light.Easy.Web.Support.Domain.Models;

    public interface ITmBaseService
    {
        Task<IApiResponse<TransactionModel>> GetTransactionById(string transactionId);

        Task<IApiResponse<TransactionModel>> UpdateExistingTransaction(OrderDTO order);

        Task<IApiResponse<TransactionModel>> DeleteTransactionById(string transactionId);

        Task<IApiResponse<FileModel>> AddTransactionFile(string transactionId, FileModel file);

        Task<IApiResponse<TransactionModel>> AddNewTransaction(OrderDTO order);

        Task<IApiResponse<List<TransactionHistoryModel>>> GetTransactionHistoryById(string transactionId);

        Task<IApiResponse<TransactionModel>> AddTransactionHistory(string transactionId, TransactionHistoryModel orderHistory);

        Task<IApiResponse<FileModel>> DeleteTransactionFileById(string transactionId, string fileId);

        Task<IApiResponse<TransactionsFilterResponseModel>> Filter(TransactionsFilterModel filter);

        Task<IApiResponse<List<TransactionModel>>> AddTransactionList(List<OrderDTO> orders);

        Task AddProcess(ProcessDTO process);

        Task DeleteHistory(string orderHistoryId);

        Task AddDocument(DocumentDTO document);

        Task DeleteDocument(string documentId);
    }
}
