namespace Light.Easy.Core.Storage.Azure.BusinessLogic
{
    using global::Azure.Storage;
    using global::Azure.Storage.Blobs;
    using global::Azure.Storage.Blobs.Models;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using System;
    using System.IO;
    using System.Threading.Tasks;

    public class StorageService : IStorageService
    {
        private readonly BlobStorageSettings settings;
        private readonly ILogger logger;

        public StorageService(IOptionsMonitor<BlobStorageSettings> options, ILogger<StorageService> logger)
        {
            this.settings = options.CurrentValue;
            this.logger = logger;
        }

        public async Task<BlobFile> GetByName(string blobName, string containerName)
        {
            var res = await this.CreateBlobContainerClient(containerName)
                .GetBlobClient(blobName)
                .DownloadAsync();

            using var mem = new MemoryStream();
            await res.Value.Content.CopyToAsync(mem);

            return new BlobFile { BlobName = blobName, Bytes = mem.ToArray(), ContentType = res.Value.ContentType };
        }

        public async Task<bool> Save(string blobName, string containerName, byte[] bytes, string contentType = "image/jpeg")
        {
            using (var mem = new MemoryStream(bytes))
            {
                await this.CreateBlobContainerClient(containerName)
                    .GetBlobClient(blobName)
                    .UploadAsync(mem, new BlobUploadOptions() { HttpHeaders = new BlobHttpHeaders() { ContentType = contentType } });

                this.logger.LogInformation($"Saved blob: {blobName} in container: {containerName} with size: {bytes.Length} and contentType: {contentType}");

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
