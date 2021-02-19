namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;

    public interface ILigService
    {
        Task<bool> SendDocumentMobile();

        Task<bool> SendDocumentFixed();

        Task<bool> SendDocumentCable();

        Task<bool> SendDocumentTv();
    }
}
