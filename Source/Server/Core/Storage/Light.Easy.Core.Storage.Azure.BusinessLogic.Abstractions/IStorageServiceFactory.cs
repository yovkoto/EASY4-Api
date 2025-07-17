namespace Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;

    public interface IStorageServiceFactory
    {
        Task<ICommonStorageService> GetStorageService(IBlobFileRequest request);
    }
}
