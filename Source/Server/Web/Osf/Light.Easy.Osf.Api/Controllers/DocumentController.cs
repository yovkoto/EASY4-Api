namespace Light.Easy.Osf.Api.Controllers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.DocumentModels;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    [ApiController]
    [Route("api/[controller]")]
    public class DocumentController : ControllerBase
    {
        private readonly ILigService ligService;
        private readonly ILogger<DocumentController> logger;

        public DocumentController(ILigService ligService, ILogger<DocumentController> logger)
        {
            this.ligService = ligService ?? throw new ArgumentNullException(nameof(ligService));
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        [HttpPost("[action]")]
        public async Task<bool> Mobile(cs cs)
        {
            this.logger.LogInformation("SendDocumentMobile");
            return await this.ligService.SendDocumentMobile(cs);
        }

        [HttpPost("[action]")]
        public async Task<bool> Fixed(cs cs)
        {
            this.logger.LogInformation("SendDocumentFixed");
            return await this.ligService.SendDocumentFixed(cs);
        }

        [HttpPost("[action]")]
        public async Task<bool> Cable(cs cs)
        {
            this.logger.LogInformation("SendDocumentCable");
            return await this.ligService.SendDocumentCable(cs);
        }

        [HttpPost("[action]")]
        public async Task<bool> Tv(cs cs)
        {
            this.logger.LogInformation("SendDocumentTv");
            return await this.ligService.SendDocumentTv(cs);
        }
    }
}
