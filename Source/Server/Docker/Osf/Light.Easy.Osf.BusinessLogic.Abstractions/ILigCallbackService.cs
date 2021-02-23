namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;

    public interface ILigCallbackService
    {
        Task<bool> GetDocumentCallback(string auftragId);
    }
}
