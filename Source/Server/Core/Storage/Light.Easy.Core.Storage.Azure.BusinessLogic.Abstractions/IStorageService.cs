namespace Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions
{
    using System.IO;
    using System.Threading.Tasks;

    public interface IStorageService
    {
        Task<Stream> GetByName(string blobName, string containerName);

        Task<bool> Save(string blobName, string containerName, byte[] bytes, string contentType = "image/jpeg");
    }
}
