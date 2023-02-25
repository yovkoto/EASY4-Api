namespace WebTester.Controllers
{
    using Light.Easy.Domain.Security;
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

        [Route("~/[controller]/[action]/{token}")]
        public IActionResult CheckToken(string token)
        {
            return Ok(EasyPrincipal.FromContext(HttpContext));
        }
    }
}