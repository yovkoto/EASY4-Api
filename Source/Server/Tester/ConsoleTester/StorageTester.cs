namespace ConsoleTester
{
    using Light.Easy.Core.Storage.Azure.Domain;
    using MassTransit;
    using System;
    using System.Reflection;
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
            var client = this.bus.CreateRequestClient<BlobFile>();

            var bytes = await System.IO.File.ReadAllBytesAsync(FilePath);

            using var request = client.Create(new
            {
                ContainerName = BlobContainers.Contracts,
                BlobName = FilePath,
                ContentType = "text/plain",
                Bytes = bytes
            });

            var response = await request.GetResponse<IBlobFileSaved<string>>();

            var savedId = response.Message.Id;
        }
    }
}
