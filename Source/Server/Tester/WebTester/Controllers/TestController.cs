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
            return this.Ok("done");
        }

        [Route("~/[controller]/[action]/{token}")]
        public IActionResult CheckToken(string token)
        {
            return this.Ok(EasyPrincipal.FromContext(this.HttpContext));
        }
    }
}