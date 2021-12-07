namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.Domain.DocumentModels;
    using System;
    using System.Threading.Tasks;
    using System.Xml;

    public interface ILigService
    {
        Task<LigDataModel> SendDocumentMobile(cs cs, OperationContextTyped<ProcessDTO> process);

        Task<LigDataModel> SendDocumentMulti(cs cs, OperationContextTyped<ProcessDTO> process);

        Task<LigDataModel> SendDocumentFixed(cs cs, OperationContextTyped<ProcessDTO> process);

        Task<LigDataModel> SendDocumentCable(cs cs, OperationContextTyped<ProcessDTO> process);

        Task<LigDataModel> SendDocumentTv(cs cs);

        Task<LigDataModel> SendDocument(object csModel);

        Task<string> UpdateCustomerReactionStatusServiceAsync(string requestId);

        Task<string> SaveDocumentCallback(XmlElement element);

        Task CsCachePersistToDb(string contractSummaryId);

        Task<Document> GetCallbackDocuByProcessId(Guid processId);
    }

    public class LigDataModel
    {
        public string ContractId { get; set; }

        public string Xml { get; set; }
    }
}
