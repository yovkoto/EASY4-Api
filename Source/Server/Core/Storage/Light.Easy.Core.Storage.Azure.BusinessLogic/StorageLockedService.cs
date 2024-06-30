namespace Light.Easy.Core.Storage.Azure.BusinessLogic
{
    using Domain;
    using global::Azure.Storage.Blobs;
    using global::Azure.Storage.Blobs.Models;
    using Abstractions;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;

    public class StorageLockedService : IStorageLockedService, ICommonStorageService
    {
        private readonly BlobLockedStorageSettings settings;
        private readonly ILogger logger;

        private readonly string accountName;
        private readonly string sasToken;

        public StorageLockedService(IOptions<BlobLockedStorageSettings> options, ILogger<StorageLockedService> logger)
        {
            this.settings = options.Value;
            this.logger = logger;
            this.accountName = this.settings.AccountName;
            this.sasToken = this.settings.SasToken;
        }

        public async Task<bool> Save(
            string blobName, 
            string containerName, 
            byte[] bytes, 
            string contentType = "image/jpeg",
            IDictionary<string, string> tags = null)
        {
            using var mem = new MemoryStream(bytes);

            var blobClient = await CreateBlobClient(containerName, blobName);

            try
            {
                await blobClient.UploadAsync(mem,
                    new BlobUploadOptions { HttpHeaders = new BlobHttpHeaders { ContentType = contentType } });
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, $"Error saving blob: {blobName} in container: {containerName}");
            }

            if (tags != null)
            {
                await blobClient.SetTagsAsync(tags);
            }

            this.logger.LogInformation($"Saved blob: {blobName} in container: {containerName} with size: {bytes.Length} and contentType: {contentType}");

            return true;
        }

        private Task<BlobClient> CreateBlobClient(string containerName, string blobName)
        {
            Uri blobUri = new($"https://{accountName}.blob.core.windows.net/{containerName}/{blobName}{sasToken}");
            BlobClient blobClient = new(blobUri);

            return Task.FromResult(blobClient);
        }
    }
}
