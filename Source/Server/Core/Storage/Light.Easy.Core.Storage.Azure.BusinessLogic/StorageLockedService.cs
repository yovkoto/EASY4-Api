namespace Light.Easy.Core.Storage.Azure.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;
    using global::Azure.Identity;
    using global::Azure.Storage.Blobs;
    using global::Azure.Storage.Blobs.Models;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Light.Easy.Domain.Common.Context;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;

    public class StorageLockedService(IOptionsMonitor<BlobLockedStorageSettings> options, ILogger<StorageLockedService> logger)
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
                this.logger.LogError(ex, "Error saving blob: {BlobName} in container: {ContainerName}", blobName, containerName);
            }

            if (tags != null)
            {
                await blobClient.SetTagsAsync(tags);
            }

            this.logger.LogInformation("Saved blob: {BlobName} in container: {ContainerName} with size: {BytesLength} and contentType: {ContentType}", blobName, containerName, bytes.Length, contentType);

            return true;
        }

        public override async Task<BaseBlobResponse> GetByName(string blobName, string containerName)
        {
            var res = await this.CreateBlobClient(containerName, blobName);

            using var mem = new MemoryStream();

            await res.DownloadToAsync(mem);

            return new BaseBlobResponse(mem.ToArray(), Light.Easy.Domain.Common.Constants.HttpContentType.ApplicationJson);
        }

        public async Task Remove(
            string blobName,
            string containerName,
            string pattern)
        {
            var blobClient = ContainerContext.Current.Environment.IsStaging()
                ? this.CreateBlobContainerClient(containerName)
                : this.CreateBlobContainerClient(containerName, blobName);

            // Fetch blobs matching the pattern
            List<string> matchingBlobs = await this.GetBlobsByPatternAsync(blobClient, pattern);

            foreach (var blob in matchingBlobs)
            {
                Console.WriteLine(blob);
            }
        }

        private Task<BlobClient> CreateBlobClient(string containerName, string blobName)
        {
            BlobClient blobClient;

            if (!ContainerContext.Current.Environment.IsStaging())
            {
                Uri blobUri = new($"https://{this.accountName}.blob.core.windows.net/{containerName}/{blobName}{this.sasToken}");

                blobClient = new(blobUri);
            }
            else
            {
                blobClient = this.CreateBlobContainerClient(containerName).GetBlobClient(blobName);
            }

            return Task.FromResult(blobClient);
        }

        private BlobContainerClient CreateBlobContainerClient(string containerName)
        {
            BlobServiceClient blobServiceClient = this.CreateBlobServiceClient();

            return blobServiceClient.GetBlobContainerClient(containerName);
        }

        private BlobContainerClient CreateBlobContainerClient(string containerName, string blobName)
        {
            var connection = $"https://{this.accountName}.blob.core.windows.net/{containerName}/{blobName}{this.sasToken}";

            return new BlobContainerClient(connection, containerName);
        }

        private BlobServiceClient CreateBlobServiceClient()
        {
            return new BlobServiceClient(new Uri($"https://{this.accountName}.blob.core.windows.net"), new DefaultAzureCredential(), new BlobClientOptions(BlobClientOptions.ServiceVersion.V2019_12_12));
        }

        private async Task<List<string>> GetBlobsByPatternAsync(BlobContainerClient containerClient, string pattern)
        {
            List<string> blobs = new List<string>();

            // List all blobs in the container
            await foreach (BlobItem blobItem in containerClient.GetBlobsAsync())
            {
                string blobName = blobItem.Name;

                // Use pattern matching (you can enhance this logic for advanced patterns)
                if (this.MatchesPattern(blobName, pattern))
                {
                    blobs.Add(blobName);
                }
            }

            return blobs;
        }

        private bool MatchesPattern(string blobName, string pattern)
        {
            string regexPattern = "^" + System.Text.RegularExpressions.Regex.Escape(pattern).Replace("\\*", ".*") + "$";

            return System.Text.RegularExpressions.Regex.IsMatch(blobName, regexPattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase, TimeSpan.FromSeconds(10));
        }
    }
}
