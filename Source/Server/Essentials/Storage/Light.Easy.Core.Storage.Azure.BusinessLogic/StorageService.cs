namespace Light.Easy.Core.Storage.Azure.BusinessLogic
{
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Microsoft.Extensions.Options;
    using System.IO;
    using System.Threading.Tasks;

    internal class StorageService : IStorageService
    {
        private readonly StorageSettings settings;

        public StorageService(IOptionsMonitor<StorageSettings> options)
        {
            this.settings = options.CurrentValue;
        }

        public Task<bool> Save(Stream stream) => throw new System.NotImplementedException();
    }
}
