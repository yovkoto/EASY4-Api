namespace Light.Easy.Web.EPM.Api.Controllers
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Store.DataAccess.Abstractions;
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
