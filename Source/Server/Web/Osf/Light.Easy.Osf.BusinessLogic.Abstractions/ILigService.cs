namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Osf.Domain.DocumentModels;
    using System.Threading.Tasks;
    using System.Xml;

    public interface ILigService
    {
        Task<string> SendDocumentMobile(cs cs);

        Task<string> SendDocumentFixed(cs cs);

        Task<string> SendDocumentCable(cs cs);

        Task<string> SendDocumentTv(cs cs);

        Task<string> UpdateCustomerReactionStatusServiceAsync(string requestId);

        Task<string> SaveDocument(XmlElement element);
    }
}
