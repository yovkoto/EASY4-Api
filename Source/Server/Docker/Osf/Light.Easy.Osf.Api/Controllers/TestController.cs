namespace Light.Easy.Osf.Api.Controllers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly ILigService ligService;
        private readonly ILogger<TestController> logger;

        public TestController(ILigService ligService, ILogger<TestController> logger, OsfSettings configuration)
        {
            this.ligService = ligService ?? throw new ArgumentNullException(nameof(ligService));
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        [HttpGet]
        public string Get()
        {
            this.logger.LogInformation("Getted api/Testttt");
            return "works";
        }

        [HttpGet("[action]")]
        public async Task<bool> SendMobile()
        {
            this.logger.LogInformation("Sending mobile");
            return await this.ligService.SendDocumentMobile();
        }
    }
}
