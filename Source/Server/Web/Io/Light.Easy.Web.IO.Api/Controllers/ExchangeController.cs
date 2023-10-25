namespace Light.Easy.Web.IO.Api.Controllers
{
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using System.Collections.Generic;
    using System;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;
    using MassTransit;
    using Light.Easy.Domain.Common;
    using Light.Easy.Web.IO.Abstractions;

    [ApiController]
    [AllowAnonymous]
    [Route("[controller]/[action]")]
    public class ExchangeController : EasyBaseController
    {
        private readonly IBus bus;
        private readonly IExchangeService exchangeService;

        public ExchangeController(IBus bus, IExchangeService exchangeService)
        {
            this.bus = bus;
            this.exchangeService = exchangeService;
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
                ContainerName = Core.Storage.Azure.Domain.Constants.BlobContainerNames.CsvEmailBlackList,
                BlobName = name,
                ContentType = HttpContentType.ApplicationCsv,
                Data = data,
                Tags = new Dictionary<string, string>()
                {
                        { Light.Easy.Core.Storage.Azure.Domain.Constants.BlobTags.Name, "csv-emailblacklist" },
                        { Light.Easy.Core.Storage.Azure.Domain.Constants.BlobTags.Date, DateTime.Now.ToString(Defaults.DefaultDateTimeFormatIso) }
                }
            });

            var response = await request.GetResponse<IBlobFileUploadResponse<string>>();

            await this.exchangeService.ImportEmailBlackList(data.ToString(), name);

            return response.Message.Id;
        }
    }
}
