namespace Light.Easy.Epos.Web.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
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
