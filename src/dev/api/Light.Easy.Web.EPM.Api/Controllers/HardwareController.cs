namespace Light.Easy.Web.EPM.Api.Controllers
{
    using Light.Easy.Core.Web.Mvc;
    using Light.Easy.Store.DataAccess.Abstractions;
    using Light.Easy.Store.Domain;
    using Microsoft.Extensions.Logging;

    public class HardwareController : ReadController<Hardware, int>
    {
        private readonly ILogger<HardwareController> logger;
        private readonly IHardwareService hardwareService;

        public HardwareController(
            IHardwareService hardwareService,
            ILogger<HardwareController> logger) : base(hardwareService)
        {
            this.logger = logger;
            this.hardwareService = hardwareService;
        }
    }
}
