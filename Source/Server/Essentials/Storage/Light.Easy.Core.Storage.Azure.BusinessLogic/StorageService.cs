namespace Light.Easy.Core.Storage.Azure.BusinessLogic
{
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Microsoft.Extensions.Options;

    internal class StorageService : IStorageService
    {
        private readonly StorageSettings settings;

        public StorageService(IOptionsMonitor<StorageSettings> options)
        {
            this.settings = options.CurrentValue;
        }


    }
}
