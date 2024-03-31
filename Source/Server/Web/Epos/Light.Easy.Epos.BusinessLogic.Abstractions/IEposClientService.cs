namespace Light.Easy.Epos.BusinessLogic.Abstractions
{
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;
    using Light.Easy.Epos.Domain;

    public interface IEposClientService
    {
        Task<EposResponse<Stream>> UploadFileAsync(Stream xmlStream, string taskId = null);

        Task<EposResponse<Stream>> CheckForResponse();

        Task AckResponses(IEnumerable<string> responseIds);
    }
}
