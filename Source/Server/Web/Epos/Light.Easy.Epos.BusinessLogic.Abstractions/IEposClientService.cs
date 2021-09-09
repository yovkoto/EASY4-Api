namespace Light.Easy.Epos.BusinessLogic.Abstractions
{
    using Light.Easy.Epos.Domain;
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;

    public interface IEposClientService
    {
        Task<EposResponse<Stream>> MakeRequest(Stream xmlStream);

        Task<EposResponse<Stream>> CheckForResponse();

        Task AckResponses(IEnumerable<string> responseIds);
    }
}
