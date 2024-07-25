namespace Light.Easy.Ds.BusinessLogic
{
    using System;
    using System.IO;
    using System.IO.Compression;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Ds.BusinessLogic.Abstractions;
    using Light.Easy.Ds.Domain.Model;
    using MassTransit;
    using Newtonsoft.Json;
    using SharpCompress.Archives.Zip;
    using SharpCompress.Common.Zip;
    using static Light.Easy.Core.Storage.Azure.Domain.Constants;
    using static Light.Easy.Domain.Common.Constants;

    public class OrderService : IOrderService
    {
        private readonly IBus bus;
        private readonly IDigitalSignArchiveRepository repo;

        public OrderService(
            IBus bus,
            IDigitalSignArchiveRepository repo)
        {
            this.bus = bus;

            this.repo = repo;
        }

        // todo: use memstream https://stackoverflow.com/questions/13806254/create-a-zip-file-without-entries-touching-the-disk

        public async Task<byte[]> Zip(Guid orderId)
        {
            var client = this.bus.CreateRequestClient<IBlobFileDownloadRequest>();

            using var request = client.Create(new
            {
                ContainerName = BlobContainerNames.Signed,
                RequiresLockedStorage = true,
                BlobName = $"archive-{orderId.ToString().ToLower()}.json"
            });

            var response = await request.GetResponse<IBlobFileDownloadResponse>();

            var str = Defaults.DefaultEncoding.GetString(await response.Message.Data.Value);

            Archive archive = null;

            try
            {
                // bckuped arhcives are in DsBridgeFormat copy/paste directly from light-storage
                var model = JsonConvert.DeserializeObject<DsBridgeRequest>(str);

                if (model.Content != null)
                {
                    archive = JsonConvert.DeserializeObject<Archive>(model.Content);
                }
            }
            catch
            {
                archive = JsonConvert.DeserializeObject<Archive>(str);
            }

            byte[] result;

            using (MemoryStream ms = new MemoryStream())
            {
                using (var arch = new System.IO.Compression.ZipArchive(ms, ZipArchiveMode.Create))
                {
                    foreach (var file in archive.SesssionFiles)
                    {
                        var zipEntry = arch.CreateEntry(file.FileName);

                        using (Stream entryStream = zipEntry.Open())
                        {
                            var bytes = Convert.FromBase64String(file.BinaryData);

                            await entryStream.WriteAsync(bytes, 0, bytes.Length);
                        }
                    }
                }

                result = ms.ToArray();
            }

            if (result == null)
            {
                throw new EasyException(ErrorCodes.Container.Ds.ArchiveZipFailed);
            }

            await this.repo.ModifyAsync(orderId, (a) =>
            {
                a.Downloaded = DateTime.Now;
            });

            return result;
        }

        public async Task<byte[]> ZipGP(Guid orderId)
        {
            var client = this.bus.CreateRequestClient<IBlobFileDownloadRequest>();

            using var request = client.Create(new
            {
                ContainerName = BlobContainerNames.Signed,
                RequiresLockedStorage = true,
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

            var archiveFolderPath = $"{tmpDirName}/contract-brand-{orderId}";

            Directory.CreateDirectory(archiveFolderPath);

            foreach (var file in model.SesssionFiles)
            {
                using var fileStr = File.Open($"{archiveFolderPath}/{file.FileName}", FileMode.Create);
                await fileStr.WriteAsync(Convert.FromBase64String(file.BinaryData));
            }

            using var str = new MemoryStream();
            ZipFile.CreateFromDirectory(archiveFolderPath, str);

            Directory.Delete(tmpDirName, true);

            await this.repo.ModifyAsync(orderId, (a) =>
            {
                a.Downloaded = DateTime.Now;
            });

            return str.ToArray();
        }
    }
}
