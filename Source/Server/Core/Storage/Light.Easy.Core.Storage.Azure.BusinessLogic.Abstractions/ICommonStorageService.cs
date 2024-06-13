namespace Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface ICommonStorageService
    {
        Task<bool> Save(string blobName, string containerName, byte[] bytes, string contentType = "image/jpeg", IDictionary<string, string> tags = null);
    }
}
