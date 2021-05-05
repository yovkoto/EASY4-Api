namespace Light.Easy.Epos.BusinessLogic.Abstractions
{
    using System.IO;
    using System.Threading.Tasks;

    public interface IEposClientService
    {
        Task<Stream> MakeRequest(Stream xmlStream);

        Task<Stream> CheckForResponse();
    }
}
