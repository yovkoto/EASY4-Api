namespace Light.Easy.Web.Store.Controllers
{
    using Light.Easy.Storage.Domain;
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
            await this.bus.Publish<IBlobFileDownloadRequest>(new
            {
                ContainerName = containerName,
                FileName = name
            });

            var client = this.bus.CreateRequestClient<IBlobFileDownloadRequest>();

            using var request = client.Create(new
            {
                ContainerName = containerName,
                FileName = name
            });

            var response = await request.GetResponse<IBlobFileDownloadResponse>();
            using var mem = new MemoryStream(response.Message.Data.Bytes);
            return new FileStreamResult(mem, response.Message.Data.ContentType);
        }
    }
}
