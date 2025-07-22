namespace Light.Easy.Web.IO.Api.Controllers
{
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.AM.Abstractions;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    [ApiController]
    [AllowAnonymous]
    [Route("[controller]/[action]")]
    public class ElearningController : EasyBaseController
    {
        private readonly IBus bus;
        private readonly IElearningService elearningService;

        public ElearningController(IBus bus, IElearningService elearningService)
        {
            this.bus = bus;
            this.elearningService = elearningService;
        }

        [HttpPost]
        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        public async Task<IActionResult> Import([FromForm] IFormFile file)
        {
            var content = await this.GetFileContentAsByteArray(file);

            string data = Encoding.UTF8.GetString(content);
            await this.elearningService.ImportElearning(data, file.FileName);

            //await this.Upload(content, file.FileName);
            return this.Ok();
        }

        private async Task<string> Upload(byte[] data, string name)
        {
            var client = this.bus.CreateRequestClient<IBlobFileUploadRequest>();

            using var request = client.Create(new
            {
                ContainerName = Core.Storage.Azure.Domain.Constants.BlobContainerNames.Elearning,
                BlobName = name,
                ContentType = HttpContentType.ApplicationCsv,
                Data = data,
                Tags = new Dictionary<string, string>()
                {
                        { Light.Easy.Core.Storage.Azure.Domain.Constants.BlobTags.Name, "elearning" },
                        { Light.Easy.Core.Storage.Azure.Domain.Constants.BlobTags.Date, DateTime.Now.ToString(Defaults.DefaultDateTimeFormatIso) }
                }
            });

            var response = await request.GetResponse<IBlobFileUploadResponse<string>>();

            return response.Message.Id;
        }
    }
}
