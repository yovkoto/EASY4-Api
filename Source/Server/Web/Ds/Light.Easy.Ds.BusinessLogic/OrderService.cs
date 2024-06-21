namespace Light.Easy.Ds.BusinessLogic
{
    using System;
    using System.IO;
    using System.IO.Compression;
    using System.Threading.Tasks;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Ds.BusinessLogic.Abstractions;
    using Light.Easy.Ds.Domain.Model;
    using MassTransit;
    using Newtonsoft.Json;
    using static Light.Easy.Core.Storage.Azure.Domain.Constants;

    public class OrderService : IOrderService
    {
        private readonly IBus bus;

        public OrderService(IBus bus)
        {
            this.bus = bus;
        }

        public async Task<byte[]> Zip(Guid orderId)
        {
            var client = this.bus.CreateRequestClient<IBlobFileDownloadRequest>();

            using var request = client.Create(new
            {
                ContainerName = BlobContainerNames.Signed,
                BlobName = $"archive-{orderId.ToString().ToLower()}.json"
            });

            var response = await request.GetResponse<IBlobFileDownloadResponse>();
            var tmpDirName = "tmp-ds-directory";
            var tmpFileName = "tmp-ds-archive.json";

            Directory.CreateDirectory(tmpDirName);

            using var memStream = new MemoryStream(await response.Message.Data.Value);
            using (var fileStream = new FileStream($"{tmpDirName}/{tmpFileName}", FileMode.Create, FileAccess.Write))
            {
                memStream.WriteTo(fileStream);
            }

            var model = JsonConvert.DeserializeObject<Archive>(await File.ReadAllTextAsync($"{tmpDirName}/{tmpFileName}"));

            // TODO: get brand from dsarchive table and set isDownloaded to true
            var archiveFolderPath = $"{tmpDirName}/contract-brand-{orderId}";
            Directory.CreateDirectory(archiveFolderPath);
            foreach (var file in model.SessionFiles)
            {
                using var fileStr = File.Open($"{archiveFolderPath}/{file.FileName}", FileMode.Create);
                await fileStr.WriteAsync(Convert.FromBase64String(file.BinaryData));
            }

            using var str = new MemoryStream();
            ZipFile.CreateFromDirectory(archiveFolderPath, str);

            Directory.Delete(tmpDirName, true);

            return str.ToArray();
        }
    }
}
