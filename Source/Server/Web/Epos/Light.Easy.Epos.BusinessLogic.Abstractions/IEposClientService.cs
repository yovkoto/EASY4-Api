namespace Light.Easy.Epos.BusinessLogic.Abstractions
{
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;
    using Light.Easy.Epos.Domain;
    using Light.Easy.Essentials.Epos.Domain.Web;

    public interface IEposClientService
    {
        Task<EposResponse<Stream>> SendAsync(EposFile file);

        Task<EposResponse<Stream>> CheckForResponse();

        Task AckResponses(IEnumerable<string> responseIds);
    }
}
