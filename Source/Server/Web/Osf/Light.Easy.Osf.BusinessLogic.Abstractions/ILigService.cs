namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using System.Xml;

    public interface ILigService
    {
        Task<bool> SendDocumentMobile();

        Task<bool> SendDocumentFixed();

        Task<bool> SendDocumentCable();

        Task<bool> SendDocumentTv();

        Task<bool> UpdateCustomerReactionStatusServiceAsync(string requestId);

        Task<string> SaveDocument(XmlElement element);
    }
}
