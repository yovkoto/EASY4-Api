namespace Light.Easy.Core.Storage.Azure.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;
    using global::Azure.Storage;
    using global::Azure.Storage.Blobs;
    using global::Azure.Storage.Blobs.Models;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;

    public class StorageService(IOptionsMonitor<BlobStorageSettings> options, ILogger<IStorageService> logger)
        : IStorageService, ICommonStorageService
    {
        protected readonly BlobStorageSettings settings = options.CurrentValue;

        protected readonly ILogger logger = logger;

        public async Task<IEnumerable<BlobResponseWithTags>> List(string containerName)
        {
            var blobService = this.CreateBlobServiceClient();

            List<BlobResponseWithTags> blobs = new List<BlobResponseWithTags>();

            try
            {
                BlobContainerClient containerClient = blobService.GetBlobContainerClient(containerName);

                await foreach (BlobItem x in containerClient.GetBlobsAsync())
                {
                    blobs.Add(new BlobResponseWithTags()
                    {
                        Name = x.Name,
                        Tags = x.Tags
                    });
                }
            }
            finally
            {
            }

            return blobs;
        }

        public async Task<IEnumerable<BlobResponseWithTags>> Search(string pattern, string containerName)
        {
            var blobService = this.CreateBlobServiceClient();

            List<BlobResponseWithTags> blobs = new List<BlobResponseWithTags>();

            try
            {
                string query = "\"Name\" = '" + pattern + "' AND \"Date\" >= '1976-12-21'";
                query = $"@container='{containerName}' and \"ContractId\" = '{pattern}'";

                await foreach (var d in blobService.GetBlobContainersAsync(BlobContainerTraits.None))
                {
                    System.Diagnostics.Trace.Write("X" + d.Name);
                }

                var a = blobService.FindBlobsByTags(query);

                await foreach (var x in blobService.FindBlobsByTagsAsync(query))
                {
                    blobs.Add(new BlobResponseWithTags()
                    {
                        Name = x.BlobName,
                        Tags = x.Tags
                    });
                }
            }
            finally
            {
            }

            return blobs;
        }

        public virtual async Task<BaseBlobResponse> GetByName(string blobName, string containerName)
        {
            var res = await this.CreateBlobContainerClient(containerName)
                .GetBlobClient(blobName)
                .DownloadAsync();

            using var mem = new MemoryStream();

            await res.Value.Content.CopyToAsync(mem);

            return new BaseBlobResponse(mem.ToArray(), res.Value.ContentType);
        }

        public virtual async Task<bool> Save(
            string blobName,
            string containerName, byte[] bytes,
            string contentType = "image/jpeg",
            IDictionary<string, string> tags = null)
        {
            using var mem = new MemoryStream(bytes);
            var blobClient = this.CreateBlobContainerClient(containerName).GetBlobClient(blobName);

            await blobClient.UploadAsync(mem, new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders
                {
                    ContentType = contentType
                }
            });

            if (tags != null)
            {
                await blobClient.SetTagsAsync(tags);
            }

            this.logger.LogInformation($"Saved blob: {blobName} in container: {containerName} with size: {bytes.Length} and contentType: {contentType}");

            return true;
        }

        public async Task Delete(string blobName, string containerName)
        {
            var res = this.CreateBlobContainerClient(containerName)
                .GetBlobClient(blobName);

            await res.DeleteAsync(DeleteSnapshotsOption.IncludeSnapshots);
        }

        public async Task Remove(string blobName, string containerName, string pattern)
        {
            var blobClient = this.CreateBlobContainerClient(containerName);

            // Fetch blobs matching the pattern
            List<string> matchingBlobs = await this.GetBlobsByPatternAsync(blobClient, pattern);

            Console.WriteLine("Matching Blobs:");

            foreach (var blob in matchingBlobs)
            {
                Console.WriteLine(blob);
            }
        }

        private BlobContainerClient CreateBlobContainerClient(string containerName)
        {
            BlobServiceClient blobServiceClient = this.CreateBlobServiceClient();

            return blobServiceClient.GetBlobContainerClient(containerName);
        }

        private BlobServiceClient CreateBlobServiceClient()
        {
            StorageSharedKeyCredential credential = new (this.settings.BlobName, this.settings.BlobKey);

            return new BlobServiceClient(new Uri($"https://{this.settings.BlobName}.blob.core.windows.net"), credential, new BlobClientOptions(BlobClientOptions.ServiceVersion.V2019_12_12));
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
