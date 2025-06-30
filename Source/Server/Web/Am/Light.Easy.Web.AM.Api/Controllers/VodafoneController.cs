namespace Light.Easy.Web.AM.Api.Controllers
{
    using Light.Easy.Domain.Data.DTO.Vodafone;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Web.AM.Abstractions;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    [Route("[controller]")]
    public class VodafoneController : EasyBaseController
    {
        private readonly ILogger<VodafoneController> logger;
        private readonly IVodafoneService mainService;

        public VodafoneController(
            ILogger<VodafoneController> logger,
            IVodafoneService mainService)
        {
            this.logger = logger;
            this.mainService = mainService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            return await EasyWrapper<ControllerDTO>.RunAuto<ControllerDTO, object>(
                () =>
            {
                return this.mainService.GetByKey(id).Result;
            },
                null, null);
        }
    }
}
