namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Osf.Domain.DocumentModels;
    using System.Threading.Tasks;
    using System.Xml;

    public interface ILigService
    {
        Task<bool> SendDocumentMobile(cs cs);

        Task<bool> SendDocumentFixed(cs cs);

        Task<bool> SendDocumentCable(cs cs);

        Task<bool> SendDocumentTv(cs cs);

        Task<bool> UpdateCustomerReactionStatusServiceAsync(string requestId);

        Task<string> SaveDocument(XmlElement element);
    }
}
