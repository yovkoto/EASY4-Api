namespace Light.Easy.Osf.Api.Controllers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Microsoft.AspNetCore.Mvc;

    public class TestController : ControllerBase
    {
        private readonly ILigService ligService;

        public TestController(ILigService ligService)
        {
            this.ligService = ligService ?? throw new ArgumentNullException(nameof(ligService));
        }

        [HttpGet("[action]")]
        public async Task<bool> SendMobile()
        {
            return await this.ligService.SendDocumentMobile();
        }
    }
}
