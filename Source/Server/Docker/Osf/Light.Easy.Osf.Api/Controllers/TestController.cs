namespace Light.Easy.Osf.Api.Controllers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly ILigService ligService;

        public TestController(ILigService ligService)
        {
            this.ligService = ligService ?? throw new ArgumentNullException(nameof(ligService));
        }

        [HttpGet]
        public string Get()
        {
            return "works";
        }

        [HttpGet("[action]")]
        public async Task<bool> SendMobile()
        {
            return await this.ligService.SendDocumentMobile();
        }
    }
}
