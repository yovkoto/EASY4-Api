namespace Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions
{
    using Light.Easy.Core.Storage.Azure.Domain;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IStorageService
    {
        Task<BaseBlobResponse> GetByName(string blobName, string containerName);

        Task<IEnumerable<BlobResponseWithTags>> Search(string pattern, string containerName);

        Task<IEnumerable<BlobResponseWithTags>> List(string containerName);

        Task<bool> Save(string blobName, string containerName, byte[] bytes, string contentType = "image/jpeg", IDictionary<string, string> tags = null);
    }
}
