namespace Light.Easy.Core.Storage.Azure.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;
    using global::Azure.Storage.Blobs;
    using global::Azure.Storage.Blobs.Models;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;

    public class StorageLockedService(IOptionsMonitor<BlobLockedStorageSettings> options, ILogger<IStorageService> logger)
        : StorageService(options, logger), IStorageService, ICommonStorageService, IStorageLockedService
    {
        private readonly string accountName = options.CurrentValue.AccountName;

        private readonly string sasToken = options.CurrentValue.SasToken;

        public override async Task<bool> Save(
            string blobName,
            string containerName,
            byte[] bytes,
            string contentType = "image/jpeg",
            IDictionary<string, string> tags = null)
        {
            using var mem = new MemoryStream(bytes);

            var blobClient = await this.CreateBlobClient(containerName, blobName);

            try
            {
                await blobClient.UploadAsync(
                    mem,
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

        public override async Task<BaseBlobResponse> GetByName(string blobName, string containerName)
        {
            var res = await this.CreateBlobClient(containerName, blobName);

            using var mem = new MemoryStream();

            await res.DownloadToAsync(mem);

            return new BaseBlobResponse(mem.ToArray(), Light.Easy.Domain.Common.Constants.HttpContentType.ApplicationJson);
        }

        private Task<BlobClient> CreateBlobClient(string containerName, string blobName)
        {
            Uri blobUri = new ($"https://{this.accountName}.blob.core.windows.net/{containerName}/{blobName}{this.sasToken}");

            BlobClient blobClient = new (blobUri);

            return Task.FromResult(blobClient);
        }
    }
}
