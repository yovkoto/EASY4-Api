namespace Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions
{
    using Light.Easy.Core.Storage.Azure.Domain;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface ICommonStorageService
    {
        Task<bool> Save(string blobName, string containerName, byte[] bytes, string contentType = "image/jpeg", IDictionary<string, string> tags = null);

        Task Remove(string blobName, string containerName, string pattern);

        Task<BaseBlobResponse> GetByName(string blobName, string containerName);
    }
}
