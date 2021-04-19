namespace ConsoleTester
{
    using Light.Easy.Core.Storage.Azure.Domain;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using MassTransit;
    using System;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class StorageTester : TesterBase
    {
        const string FilePath = "./Data/Storage/test.txt";
        private readonly IBus bus;

        public StorageTester(IBus bus) : base("storage")
        {
            this.bus = bus;
        }

        public override async Task Run()
        {
            var client = this.bus.CreateRequestClient<IBlobFileUploadRequest>();

            var bytes = await System.IO.File.ReadAllBytesAsync(FilePath);

            using var request = client.Create(new
            {
                ContainerName = BlobContainers.Contracts,
                BlobName = "test.txt",
                ContentType = "text/plain",
                Data = bytes
            });

            var response = await request.GetResponse<IBlobFileUploadResponse<string>>();

            var savedId = response.Message.Id;

            bool success = await TestDownload(savedId, BlobContainers.Contracts);
        }

        private async Task<bool> TestDownload(string blobName, string containerName)
        {
            var client = this.bus.CreateRequestClient<IBlobFileDownloadRequest>();
            using var request = client.Create(new
            {
                ContainerName = containerName,
                BlobName = blobName
            });

            var response = await request.GetResponse<IBlobFileDownloadResponse>();
            var bytes = await response.Message.Data.Value;
            return bytes.Length > 0;
        }
    }
}
