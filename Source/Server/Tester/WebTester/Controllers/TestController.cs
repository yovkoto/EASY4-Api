namespace WebTester.Controllers
{
    using Microsoft.AspNetCore.Mvc;

    [Route("[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        public TestController()
        {
        }

        public IActionResult Get()
        {
            return Ok("done");
        }

    }
}