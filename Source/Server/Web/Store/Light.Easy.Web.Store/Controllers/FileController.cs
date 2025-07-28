namespace Light.Easy.Web.Store.Controllers
{
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using System.IO;
    using System.Threading.Tasks;

    [Route("[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly IBus bus;

        public FileController(IBus bus)
        {
            this.bus = bus;
        }

        [HttpGet]
        public async Task<FileStreamResult> Download(string name, string containerName)
        {
            var client = this.bus.CreateRequestClient<IBlobFileDownloadRequest>();

            using var request = client.Create(new
            {
                ContainerName = containerName,
                BlobName = name
            });

            var response = await request.GetResponse<IBlobFileDownloadResponse>();

            var mem = new MemoryStream(await response.Message.Data.Value);
            return new FileStreamResult(mem, response.Message.ContentType);
        }
    }
}
