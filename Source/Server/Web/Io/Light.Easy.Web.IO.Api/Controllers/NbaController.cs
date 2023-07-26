namespace Light.Easy.Web.IO.Api.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.IO.Domain.DTO;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using static Light.Easy.Domain.Common.Constants;

    [ApiController]
    [AllowAnonymous]
    [Route("[controller]/[action]")]
    public class NbaController : EasyBaseController
    {
        private readonly IBus bus;

        public NbaController(IBus bus)
        {
            this.bus = bus;
        }

        [HttpPost]
        public async Task<IActionResult> Upload(FileUploadDto model)
        {
            var client = this.bus.CreateRequestClient<IBlobFileUploadRequest>();

            using var request = client.Create(new
            {
                ContainerName = Core.Storage.Azure.Domain.Constants.BlobContainerNames.IoNba,
                BlobName = model.Name,
                ContentType = HttpContentType.ApplicationCsv,
                Data = System.Text.Encoding.UTF8.GetBytes(model.Data),
                Tags = new Dictionary<string, string>()
                {
                        { Light.Easy.Core.Storage.Azure.Domain.Constants.BlobTags.Name , "io-nba" },
                        { Light.Easy.Core.Storage.Azure.Domain.Constants.BlobTags.Date , DateTime.Now.ToString(Defaults.DefaultDateTimeFormatIso) }
                }
            });
            var response = await request.GetResponse<IBlobFileUploadResponse<string>>();

            return this.Ok(response);
        }
    }
}
