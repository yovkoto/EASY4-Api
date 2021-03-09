namespace Light.Easy.Core.Storage.Azure.BusinessLogic
{
    using global::Azure.Storage;
    using global::Azure.Storage.Blobs;
    using global::Azure.Storage.Blobs.Models;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Microsoft.Extensions.Options;
    using System;
    using System.IO;
    using System.Threading.Tasks;

    internal class StorageService : IStorageService
    {
        private readonly StorageSettings settings;

        public StorageService(IOptionsMonitor<StorageSettings> options)
        {
            this.settings = options.CurrentValue ?? throw new ArgumentNullException(nameof(options));
        }

        public async Task<bool> Save(string name, Stream stream, string contentType = "image/jpeg")
        {
            StorageSharedKeyCredential credential = new StorageSharedKeyCredential(this.settings.BlobName, this.settings.BlobKey);
            BlobServiceClient blobServiceClient = new BlobServiceClient(new Uri($"https://{this.settings.BlobName}.blob.core.windows.net"), credential, new BlobClientOptions(BlobClientOptions.ServiceVersion.V2019_12_12));

            await blobServiceClient
                .GetBlobContainerClient(settings.BlobContainerName)
                .GetBlobClient(name)
                .UploadAsync(stream, new BlobUploadOptions() { HttpHeaders = new BlobHttpHeaders() { ContentType = contentType } });

            return true;
        }
    }
}
