namespace Light.Easy.Epos.Web.Controllers
{
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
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

            logger.LogInformation($"Recieved input file from: {Request.HttpContext.Connection.RemoteIpAddress}, {Request.Headers["X-Forwarded-Host"]}, {Request.Headers["X-Forwarded-For"]}, {Request.Headers["X-Real-IP"]}");

            await this.bus.Publish<IEposRequestMessage>(new
            {
                file.FileName,
                Requestor = Request.HttpContext.Connection.RemoteIpAddress.ToString(),
                Xml = file.OpenReadStream(),
                InputCreated = DateTime.Now
            });
        }

        [HttpPost("[action]")]
        public async Task MakeRequestMulti(IEnumerable<IFormFile> files)
        {
            foreach (var file in files)
            {
                if (file == null || file.Length == 0 || string.IsNullOrEmpty(file.FileName) || !file.FileName.EndsWith(".xml"))
                {
                    throw new System.ArgumentException("Invalid file (Missing filename or file size is 0 or is not .xml extension");
                }

                await this.bus.Publish<IEposRequestMessage>(new
                {
                    file.FileName,
                    Requestor = Request.HttpContext.Connection.RemoteIpAddress.ToString(),
                    Xml = file.OpenReadStream(),
                    InputCreated = DateTime.Now
                });
            }
        }
    }
}
