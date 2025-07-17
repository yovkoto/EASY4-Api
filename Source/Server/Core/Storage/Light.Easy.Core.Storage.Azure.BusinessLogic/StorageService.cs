namespace Light.Easy.Core.Storage.Azure.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;
    using global::Azure.Identity;
    using global::Azure.Storage;
    using global::Azure.Storage.Blobs;
    using global::Azure.Storage.Blobs.Models;
    using global::Azure.Storage.Files.Shares;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Extensions;
    using Microsoft.Extensions.Hosting;
    using Light.Easy.Domain.Common;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Security.Cryptography.X509Certificates;
    using System.Threading.Tasks;

    public class StorageArchiveService(IOptionsMonitor<BlobStorageArchiveSettings> options, ILogger<IStorageService> logger) : StorageService(options, logger), IStorageArchiveService
    {
    }

    public class StorageService(IOptionsMonitor<BlobStorageSettings> options, ILogger<IStorageService> logger)
        : IStorageService, ICommonStorageService
    {
        private BlobStorageSettings settings = options.CurrentValue;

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

        public async Task Share(
            string name,
            string container,
            byte[] bytes)
        {
            string connectionString = $"DefaultEndpointsProtocol=https;AccountName={this.settings.BlobName};AccountKey={this.settings.BlobKey};EndpointSuffix=core.windows.net";

            var target = container.Split(Defaults.DefaultKeyValueSeparator);

            // Create the ShareClient
            ShareClient share = new ShareClient(connectionString, target[0]);

            // Get root or subdirectory
            ShareDirectoryClient directory = string.IsNullOrEmpty(target[1])
                ? share.GetRootDirectoryClient()
                : share.GetDirectoryClient(target[1]);

            // Ensure the directory exists (optional)
            await directory.CreateIfNotExistsAsync();

            // Get reference to the file
            ShareFileClient file = directory.GetFileClient(name);

            // Create the file on Azure File Share
            await file.CreateAsync(bytes.Length);

            // Upload content
            using var stream = new MemoryStream(bytes);

            await file.UploadAsync(stream);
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

        public async Task<List<string>> Remove(string containerName, string pattern)
        {
            List<string> res = new List<string>();

            var blobClient = this.CreateBlobContainerClient(containerName);

            // Fetch blobs matching the pattern
            List<BlobItem> matchingBlobs = await this.GetBlobsByPatternAsync(blobClient, pattern);

            foreach (var blob in matchingBlobs)
            {
                this.logger.LogInformation($"Remove blob {blob.Name} from {containerName}");

                BlobClient bc = blobClient.GetBlobClient(blob.Name);

                await bc.DeleteIfExistsAsync();

                res.Add(blob.Name);
            }

            return res;
        }

        public async Task<List<string>> Filter(string containerName, string pattern)
        {
            List<string> res = new List<string>();

            var blobClient = this.CreateBlobContainerClient(containerName);

            List<BlobItem> matchingBlobs = await this.GetBlobsByPatternAsync(blobClient, pattern);

            foreach (var blob in matchingBlobs)
            {
                res.Add(blob.Name);
            }

            return res;
        }

        private BlobContainerClient CreateBlobContainerClient(string containerName)
        {
            BlobServiceClient blobServiceClient = this.CreateBlobServiceClient();

            return blobServiceClient.GetBlobContainerClient(containerName);
        }

        private BlobServiceClient CreateBlobServiceClient()
        {
            if (!ContainerContext.Current.IsStagingEnvironment)
            {
                StorageSharedKeyCredential credential = new(this.settings.BlobName, this.settings.BlobKey);

                return new BlobServiceClient(new Uri($"https://{this.settings.BlobName}.blob.core.windows.net"), credential, new BlobClientOptions(BlobClientOptions.ServiceVersion.V2019_12_12));
            }

            return new BlobServiceClient(new Uri($"https://{this.settings.AccountName}.blob.core.windows.net"), new DefaultAzureCredential(), new BlobClientOptions(BlobClientOptions.ServiceVersion.V2019_12_12));
        }

        private async Task<List<BlobItem>> GetBlobsByPatternAsync(BlobContainerClient containerClient, string pattern)
        {
            List<BlobItem> blobs = new List<BlobItem>();

            // List all blobs in the container
            await foreach (BlobItem blobItem in containerClient.GetBlobsAsync())
            {
                string blobName = blobItem.Name;

                // Use pattern matching (you can enhance this logic for advanced patterns)
                if (blobName.MatchesPattern(pattern))
                {
                    blobs.Add(blobItem);
                }
            }

            return blobs;
        }
    }
}
