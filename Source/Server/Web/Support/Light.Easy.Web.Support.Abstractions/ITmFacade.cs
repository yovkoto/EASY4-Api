namespace Light.Easy.Web.Support.Abstractions
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Fibre.Domain.Classes.DTO.External.Responses;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Support.Domain.Models;
    using CableModel = Light.Easy.Cable.Domain.Model;
    using OteloModel = Light.Easy.Web.Otelo.Domain.Model;

    public interface ITmFacade
    {
        void AddTransactionsForProcess(ProcessDTO processDto);

        void UpdateTransactionsForProcess(ProcessDTO processDto);

        void AddOrderHistory(OrderHistoryDTO orderHistory, string ktmToken = "");

        void AddFile(ProcessDTO processDto, IApiResponse<OteloModel.Document.Document> document);

        void AddFile(OrderDTO order, CableModel.Document document);

        void AddFile(OrderDTO order, ActivationOrderPrintResponseRaw activationOrderPrintResponseRaw);

        // from E3
        void AddTransactionsFromE3(TransactionModel transaction);

        void UpdateTransactionsFromE3(TransactionModel transaction);
    }
}
