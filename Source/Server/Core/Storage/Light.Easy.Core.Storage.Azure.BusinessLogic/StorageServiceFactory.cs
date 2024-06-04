namespace Light.Easy.Core.Storage.Azure.BusinessLogic
{
    using Abstractions;
    using Domain;
    using Domain.Messaging;
    using System;
    using System.Threading.Tasks;

    public class StorageServiceFactory(IStorageService storageService, IStorageLockedService storageLockedService)
        : IStorageServiceFactory
    {
        private readonly IStorageService storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
        private readonly IStorageLockedService storageLockedService = storageLockedService ?? throw new ArgumentNullException(nameof(storageLockedService));

        public Task<ICommonStorageService> GetStorageService(IBlobFileUploadRequest request)
        {
            if (request.RequiresLockedStorage)
            {
                return Task.FromResult((ICommonStorageService)storageLockedService);
            }
            return Task.FromResult((ICommonStorageService)storageService);
        }
    }
}
