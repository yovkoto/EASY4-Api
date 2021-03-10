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

    public class StorageService : IStorageService
    {
        private readonly BlobStorageSettings settings;

        public StorageService(IOptionsMonitor<BlobStorageSettings> options)
        {
            this.settings = options.CurrentValue ?? throw new ArgumentNullException(nameof(options));
        }

        public async Task<Stream> GetByName(string blobName, string containerName)
        {
            var res = await this.CreateBlobContainerClient(containerName)
                .GetBlobClient(blobName)
                .DownloadAsync();

            return res.Value.Content;
        }

        public async Task<bool> Save(string blobName, string containerName, byte[] bytes, string contentType = "image/jpeg")
        {
            using (var mem = new MemoryStream(bytes))
            {
                await this.CreateBlobContainerClient(containerName)
                    .GetBlobClient(blobName)
                    .UploadAsync(mem, new BlobUploadOptions() { HttpHeaders = new BlobHttpHeaders() { ContentType = contentType } });

                return true;
            }
        }

        private BlobContainerClient CreateBlobContainerClient(string containerName)
        {
            StorageSharedKeyCredential credential = new StorageSharedKeyCredential(this.settings.BlobName, this.settings.BlobKey);
            BlobServiceClient blobServiceClient = new BlobServiceClient(new Uri($"https://{this.settings.BlobName}.blob.core.windows.net"), credential, new BlobClientOptions(BlobClientOptions.ServiceVersion.V2019_12_12));

            return blobServiceClient.GetBlobContainerClient(containerName);
        }
    }
}
