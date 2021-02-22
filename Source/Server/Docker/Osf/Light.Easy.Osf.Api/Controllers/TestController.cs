namespace Light.Easy.Osf.Api.Controllers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly ILigService ligService;
        private readonly ILogger<TestController> logger;

        public TestController(ILigService ligService, ILogger<TestController> logger)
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
        public async Task<bool> SendDocumentMobile()
        {
            this.logger.LogInformation("SendDocumentMobile");
            return await this.ligService.SendDocumentMobile();
        }

        [HttpGet("[action]")]
        public async Task<bool> SendDocumentFixed()
        {
            this.logger.LogInformation("SendDocumentFixed");
            return await this.ligService.SendDocumentFixed();
        }

        [HttpGet("[action]")]
        public async Task<bool> SendDocumentCable()
        {
            this.logger.LogInformation("SendDocumentCable");
            return await this.ligService.SendDocumentCable();
        }

        [HttpGet("[action]")]
        public async Task<bool> SendDocumentTv()
        {
            this.logger.LogInformation("SendDocumentTv");
            return await this.ligService.SendDocumentTv();
        }
    }
}
