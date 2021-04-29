namespace Light.Easy.Epos.BusinessLogic.Abstractions
{
    using Light.Easy.Epos.Domain;
    using System.IO;
    using System.Threading.Tasks;

    public interface IEposClientService
    {
        Task<Stream> MakeRequest(Stream xmlStream, EposRequestSettings requestSettings);

        Task<Stream> CheckForResponse(EposRequestSettings requestSettings);
    }
}
