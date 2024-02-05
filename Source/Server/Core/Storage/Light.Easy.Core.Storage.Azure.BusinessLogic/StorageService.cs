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

    public class StorageService : IStorageService
    {
        private readonly BlobStorageSettings settings;
        private readonly ILogger logger;

        public StorageService(IOptionsMonitor<BlobStorageSettings> options, ILogger<StorageService> logger)
        {
            this.settings = options.CurrentValue;
            this.logger = logger;
        }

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

        public async Task<BaseBlobResponse> GetByName(string blobName, string containerName)
        {
            var res = await this.CreateBlobContainerClient(containerName)
                .GetBlobClient(blobName)
                .DownloadAsync();

            using var mem = new MemoryStream();

            await res.Value.Content.CopyToAsync(mem);

            return new BaseBlobResponse(mem.ToArray(), res.Value.ContentType);
        }

        public async Task<bool> Save(
            string blobName,
            string containerName, byte[] bytes,
            string contentType = "image/jpeg",
            IDictionary<string, string> tags = null)
        {
            using (var mem = new MemoryStream(bytes))
            {
                var cl = this.CreateBlobContainerClient(containerName)
                    .GetBlobClient(blobName);

                await cl.UploadAsync(mem, new BlobUploadOptions() { HttpHeaders = new BlobHttpHeaders() { ContentType = contentType } });

                try
                {
                    if (tags != null)
                    {
                        await cl.SetTagsAsync(tags);
                    }
                }
                finally
                {
                }

                this.logger.LogInformation($"Saved blob: {blobName} in container: {containerName} with size: {bytes.Length} and contentType: {contentType}");

                return true;
            }
        }

        private BlobContainerClient CreateBlobContainerClient(string containerName)
        {
            BlobServiceClient blobServiceClient = this.CreateBlobServiceClient();

            return blobServiceClient.GetBlobContainerClient(containerName);
        }

        private BlobServiceClient CreateBlobServiceClient()
        {
            StorageSharedKeyCredential credential = new StorageSharedKeyCredential(this.settings.BlobName, this.settings.BlobKey);

            return new BlobServiceClient(new Uri($"https://{this.settings.BlobName}.blob.core.windows.net"), credential, new BlobClientOptions(BlobClientOptions.ServiceVersion.V2019_12_12));
        }
    }
}
