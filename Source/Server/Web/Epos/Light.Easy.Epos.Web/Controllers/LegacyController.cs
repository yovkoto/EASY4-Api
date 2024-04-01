namespace Light.Easy.Epos.Web.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Messaging;
    using Light.Easy.Epos.Domain.Model;
    using Light.Easy.Essentials.Epos.Domain.Web;
    using MassTransit;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    [ApiController]
    [Route("[controller]")]
    public class LegacyController : EasyBaseController
    {
        private readonly IBus bus;
        private readonly ICache cache;
        private readonly ILogger<EposController> logger;
        private readonly IEposLegacyService legacyEpos;

        public LegacyController(
            IBus bus,
            ICache cache,
            ILogger<EposController> logger,
            IEposLegacyService legacyEpos)
        {
            this.bus = bus;
            this.logger = logger;
            this.cache = cache;
            this.legacyEpos = legacyEpos;
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Process(OperationContextTyped<EposFile> context)
        {
            return await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, object>(
                async () =>
                {
                    return BaseWrapperResponse.Ok(await this.legacyEpos.ProcessAsync(context));
                },
                null, null);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0 || string.IsNullOrEmpty(file.FileName) || !file.FileName.EndsWith(".xml"))
            {
                throw new ArgumentException("Invalid file (Missing filename or file size is 0 or is not .xml extension");
            }

            OperationContextTyped<EposFile> cx = new OperationContextTyped<EposFile>()
            {
                Id = Guid.NewGuid(),
                Model = new EposFile()
                {
                    Filename = file.FileName,
                    Content = new StreamReader(file.OpenReadStream()).ReadToEnd(),
                    ContentEncoding = Constants.ContentEncoding.Plain
                }
            };

            return await this.Process(cx);
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<IActionResult> Status()
        {
            return await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, object>(
                async () =>
                {
                    return BaseWrapperResponse.Ok(await this.legacyEpos.StatusAsync());
                },
                null, null);
        }
    }
}
