namespace Light.Easy.Web.Dsl.Controllers
{
    using Light.Easy.Dsl.BusinessLogic.Abstractions;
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
        public async Task<string> Get(string city, string zip, string street)
        {
            await this.availabilityService.GetAvailabilityAsync(city, zip, street);

            return "ok";
        }
    }
}
