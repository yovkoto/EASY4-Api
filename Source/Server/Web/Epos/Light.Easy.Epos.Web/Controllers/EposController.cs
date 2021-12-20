namespace Light.Easy.Epos.Web.Controllers
{
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    [Route("[controller]")]
    [ApiController]
    public class EposController : ControllerBase
    {
        private readonly IBus bus;

        private readonly ILogger<EposController> logger;

        public EposController(IBus bus, ILogger<EposController> logger)
        {
            this.bus = bus;
            this.logger = logger;
        }

        [HttpPost]
        public async Task MakeRequest(IFormFile file)
        {
            if (file == null || file.Length == 0 || string.IsNullOrEmpty(file.FileName) || !file.FileName.EndsWith(".xml"))
            {
                throw new System.ArgumentException("Invalid file (Missing filename or file size is 0 or is not .xml extension");
            }

            await this.bus.Publish<IEposRequestMessage>(new
            {
                file.FileName,
                Xml = file.OpenReadStream()
            });
        }
    }
}
