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
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;

    public class StorageLockedService(IOptionsMonitor<BlobLockedStorageSettings> options, ILogger<IStorageService> logger)
        : StorageService(options, logger), IStorageService, ICommonStorageService, IStorageLockedService
    {
        private readonly string accountName = options.CurrentValue.AccountName;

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
            Uri blobUri = new ($"https://{this.accountName}.blob.core.windows.net/{containerName}/{blobName}");

            BlobClient blobClient = new BlobClient(blobUri, new DefaultAzureCredential(), new BlobClientOptions());

            return Task.FromResult(blobClient);
        }

        private async Task<List<string>> GetBlobsByPatternAsync(BlobContainerClient containerClient, string pattern)
        {
            List<string> blobs = new List<string>();

            // List all blobs in the container
            await foreach (BlobItem blobItem in containerClient.GetBlobsAsync())
            {
                string blobName = blobItem.Name;

                // Use pattern matching (you can enhance this logic for advanced patterns)
                if (MatchesPattern(blobName, pattern))
                {
                    blobs.Add(blobName);
                }
            }

            return blobs;
        }

        private bool MatchesPattern(string blobName, string pattern)
        {
            string regexPattern = "^" + System.Text.RegularExpressions.Regex.Escape(pattern).Replace("\\*", ".*") + "$";

            return System.Text.RegularExpressions.Regex.IsMatch(blobName, regexPattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        }
    }
}
