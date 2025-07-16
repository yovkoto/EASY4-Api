namespace Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions
{
    using Light.Easy.Core.Storage.Azure.Domain;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface ICommonStorageService
    {
        Task Share(string blobName, string containerName, byte[] bytes);

        Task<bool> Save(string blobName, string containerName, byte[] bytes, string contentType = "image/jpeg", IDictionary<string, string> tags = null);

        /// <summary>
        /// Will try to remove all blobs matching the pattern from the given container.
        /// </summary>
        /// <param name="containerName">The containing folder.</param>
        /// <param name="pattern">Pattern to match.</param>
        /// <returns><see cref="Task"/>.</returns>
        Task<List<string>> Remove(string containerName, string pattern);

        /// <summary>
        /// Will try to find all blobs matching the pattern from the given container.
        /// </summary>
        /// <param name="containerName">The containing folder.</param>
        /// <param name="pattern">Pattern to match.</param>
        /// <returns><see cref="Task"/>.</returns>
        Task<List<string>> Filter(string containerName, string pattern);

        Task<BaseBlobResponse> GetByName(string blobName, string containerName);
    }
}
