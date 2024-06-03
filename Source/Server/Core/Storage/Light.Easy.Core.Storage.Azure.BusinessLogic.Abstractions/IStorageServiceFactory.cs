namespace Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions
{
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using System.Threading.Tasks;

    public interface IStorageServiceFactory
    {
        Task<ICommonStorageService> GetStorageService(IBlobFileUploadRequest request);
    }
}
