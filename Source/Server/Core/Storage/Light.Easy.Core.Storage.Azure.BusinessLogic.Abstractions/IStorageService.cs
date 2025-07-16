namespace Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions
{
    using Domain;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IStorageService
    {
        Task<BaseBlobResponse> GetByName(string blobName, string containerName);

        Task<IEnumerable<BlobResponseWithTags>> Search(string pattern, string containerName);

        Task<IEnumerable<BlobResponseWithTags>> List(string containerName);

        Task Delete(string blobName, string containerName);
    }

    public interface IStorageArchiveService : IStorageService { }
}
