namespace Light.Easy.Epos.BusinessLogic.Abstractions
{
    using Light.Easy.Epos.Domain;
    using Light.Easy.Essentials.Epos.Domain.Web;
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;

    public interface IEposClientService
    {
        Task<EposResponse<Stream>> SendAsync(EposFile file);

        Task<EposResponse<Stream>> CheckForResponse();

        Task ProcessAnswer(EposResponse<Stream> response, bool withAck);

        Task AckResponses(IEnumerable<string> responseIds);
    }
}
