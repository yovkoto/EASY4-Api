namespace Light.Easy.Core.Storage.Azure.BusinessLogic
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;

    public class StorageServiceFactory(IStorageService storageService,
        IStorageArchiveService storageArchive,
        IStorageLockedService storageLockedService)
        : IStorageServiceFactory
    {
        private readonly IStorageService storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));

        private readonly IStorageArchiveService storageArchive = storageArchive ?? throw new ArgumentNullException(nameof(storageArchive));

        private readonly IStorageLockedService storageLockedService = storageLockedService ?? throw new ArgumentNullException(nameof(storageLockedService));

        public Task<ICommonStorageService> GetStorageService(IBlobFileRequest request)
        {
            if (request != null && request.RequiresLockedStorage)
            {
                return Task.FromResult((ICommonStorageService)this.storageLockedService);
            }

            if (request != null && request.IsArchive)
            {
                return Task.FromResult((ICommonStorageService)this.storageArchive);
            }

            return Task.FromResult((ICommonStorageService)this.storageService);
        }
    }
}
