namespace Light.Easy.Web.Unity.Controllers
{
    using Light.Easy.Unity.BusinessLogic.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private readonly IAvailabilityService availabilityService;

        public TestController(IAvailabilityService availabilityService)
        {
            this.availabilityService = availabilityService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<string> Get(string city, string zip, string street)
        {
            await this.availabilityService.GetAvailabilityAsync(city, zip, street);

            return "ok";
        }
    }
}
