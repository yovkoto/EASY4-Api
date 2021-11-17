namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.Domain.DocumentModels;
    using System.Threading.Tasks;
    using System.Xml;

    public interface ILigService
    {
        Task<LigDataModel> SendDocumentMobile(cs cs, string contractId = null, OrderDTO order = null);

        Task<LigDataModel> SendDocumentMulti(cs cs, string contractId = null, ProcessDTO order = null);

        Task<LigDataModel> SendDocumentFixed(cs cs, OrderDTO order = null);

        Task<LigDataModel> SendDocumentCable(cs cs, string contractId = null, OrderDTO order = null);

        Task<LigDataModel> SendDocumentTv(cs cs);

        Task<LigDataModel> SendDocument(object csModel);

        Task<string> UpdateCustomerReactionStatusServiceAsync(string requestId);

        Task<string> SaveDocumentCallback(XmlElement element);
    }

    public class LigDataModel
    {
        public string ContractId { get; set; }

        public string Xml { get; set; }
    }
}
