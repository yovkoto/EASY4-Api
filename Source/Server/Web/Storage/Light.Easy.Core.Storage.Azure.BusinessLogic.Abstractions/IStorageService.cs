using System.IO;
using System.Threading.Tasks;

namespace Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions
{
    public interface IStorageService
    {
        Task<Stream> GetByName(string blobName, string containerName);

        Task<bool> Save(string blobName, string containerName, Stream stream, string contentType = "image/jpeg");
    }
}
