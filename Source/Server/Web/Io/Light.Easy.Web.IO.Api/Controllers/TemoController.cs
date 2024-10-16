namespace Light.Easy.Web.IO.Api.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.IO.Abstractions;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using static Light.Easy.Core.Storage.Azure.Domain.Constants;
    using static Light.Easy.Domain.Common.Constants;

    [ApiController]
    [AllowAnonymous]
    [Route("[controller]/[action]")]
    public class TemoController : EasyBaseController
    {
        private readonly ILogger<TemoController> logger;
        private readonly ITemoService temoService;
        private readonly IBus bus;

        public TemoController(
            ILogger<TemoController> logger,
            ITemoService temoService,
            IBus bus)
            : base()
        {
            this.logger = logger;
            this.temoService = temoService;
            this.bus = bus;
        }

        [HttpPost]
        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        public async Task<IActionResult> Import([FromForm] IFormFile file)
        {
            var content = await this.GetFileContentAsByteArray(file);

            await this.Upload(content, file.FileName);

            return this.Ok();
        }

        private async Task<string> Upload(byte[] data, string name)
        {
            var client = this.bus.CreateRequestClient<IBlobFileUploadRequest>();

            using var request = client.Create(new
            {
                ContainerName = Core.Storage.Azure.Domain.Constants.BlobContainerNames.CsvTemoUctDialer,
                BlobName = name,
                ContentType = HttpContentType.ApplicationCsv,
                Data = data,
                Tags = new Dictionary<string, string>()
                {
                        { Light.Easy.Core.Storage.Azure.Domain.Constants.BlobTags.Name, "csv-uctdialer" },
                        { Light.Easy.Core.Storage.Azure.Domain.Constants.BlobTags.Date, DateTime.Now.ToString(Defaults.DefaultDateTimeFormatIso) }
                }
            });

            var response = await request.GetResponse<IBlobFileUploadResponse<string>>();

            return response.Message.Id;
        }

        [HttpGet]
        [Route("~/[controller]/[action]/{id}")]
#if DEBUG
        [AllowAnonymous]
#else
        [Authorize(Policy = Policies.SmsSender)]
#endif
        [AuthorizeRoles(Roles.PortalAdministrator, Roles.Temo.Dealer, Roles.E3User)]
        public async Task<IActionResult> UctDialer(string id) => this.Ok(await this.temoService.Find(id));

        [HttpGet]
        [Route("~/[controller]/uctdialer/list")]
#if DEBUG
        [AllowAnonymous]
#else
        [Authorize(Policy = Policies.SmsSender)]
#endif
        public async Task<IActionResult> UctDialerCsv()
        {
            var client = this.bus.CreateRequestClient<IBlobListRequest>();

            using var request = client.Create(new
            {
                ContainerName = BlobContainerNames.CsvTemoUctDialer
            });

            var res = await request.GetResponse<IBlobList>();

            return this.Ok(res.Message.Data.Select(x => x.Name).ToList());
        }

        [HttpGet]
        [Route("~/[controller]/uctdialer/download/{id}")]
        public async Task<IActionResult> UctDialerDownload(string id)
        {
            try
            {
                var client = this.bus.CreateRequestClient<IBlobFileDownloadRequest>();

                using var request = client.Create(new
                {
                    ContainerName = BlobContainerNames.CsvTemoUctDialer,
                    BlobName = id
                });

                var responseDld = await request.GetResponse<IBlobFileDownloadResponse>();

                var mem = new MemoryStream(await responseDld.Message.Data.Value);

                return new FileStreamResult(mem, responseDld.Message.ContentType);
            }
            catch
            {
                this.logger.LogError($"Failed to download: {id}");
            }

            return this.NotFound();
        }

        [HttpDelete]
        [Route("~/[controller]/uctdialer/confirm/{filename}")]
        public async Task<IActionResult> UctDialerDelete(string filename)
        {
            try
            {
                var client = this.bus.CreateRequestClient<IBlobFileDeleteRequest>();

                using var request = client.Create(new
                {
                    ContainerName = BlobContainerNames.CsvTemoUctDialer,
                    BlobName = filename
                });

                var responseDld = await request.GetResponse<IBlobFileDeleteRequest>();

                return this.Ok();
            }
            catch
            {
                this.logger.LogError($"Failed to delete: {filename}");
            }

            return this.NotFound();
        }
    }
}
