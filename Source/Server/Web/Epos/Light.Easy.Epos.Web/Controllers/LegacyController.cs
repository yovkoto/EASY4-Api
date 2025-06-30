namespace Light.Easy.Epos.Web.Controllers
{
    using Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Essentials.Epos.Domain.Web;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System;
    using System.IO;
    using System.Threading.Tasks;

    [ApiController]
    [Route("[controller]")]
    public class LegacyController : EasyBaseController
    {
        private readonly IBus bus;
        private readonly ICache cache;
        private readonly ILogger<EposController> logger;
        private readonly IEposLegacyService legacyEpos;
        private readonly EposContext eposContext;

        public LegacyController(
            IBus bus,
            ICache cache,
            ILogger<EposController> logger,
            IEposLegacyService legacyEpos,
            EposContext eposContext)
        {
            this.bus = bus;
            this.logger = logger;
            this.cache = cache;
            this.legacyEpos = legacyEpos;
            this.eposContext = eposContext;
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
                    Content = await new StreamReader(file.OpenReadStream()).ReadToEndAsync(),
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

        [HttpGet]
        [Route("admin/[action]")]
        [Authorize(Roles = Roles.PortalAdministrator)]
        public async Task<IActionResult> Stat() => this.Ok(await this.eposContext.Balancer.ListAsync());

        [HttpPost]
        [Route("admin/{id}/[action]")]
        [Authorize(Roles = Roles.PortalAdministrator)]
        public async Task<IActionResult> Reset(string id) => this.Ok(await this.eposContext.Balancer.ResetAsync(id));

        [HttpDelete]
        [Route("admin/{id}/[action]")]
        [Authorize(Roles = Roles.PortalAdministrator)]
        public async Task<IActionResult> Remove(string id)
        {
            this.logger.LogInformation($"Remove client: {id}");

            await this.eposContext.Balancer.RemoveAsync(id);

            return this.Ok();
        }

        [HttpPost]
        [Route("admin/{id}/[action]/{value}")]
        [Authorize(Roles = Roles.PortalAdministrator)]
        public async Task<IActionResult> Status(string id, int value)
        {
            _ = await this.eposContext.Balancer.ChangeAsync(id, (c) =>
            {
                c.Status.AddRemove<EServiceStatus>((EServiceStatus)value);
            });

            return await this.Stat();
        }
    }
}
