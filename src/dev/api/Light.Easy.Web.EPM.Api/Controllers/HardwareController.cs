using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Light.Easy.Core.Web.Mvc;
using Light.Easy.Store.DataAccess.Abstractions;
using Light.Easy.Store.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Light.Easy.Web.EPM.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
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
