#if DEBUG
namespace Light.Easy.Web.EPM.Api.Controllers
{
    using Microsoft.AspNetCore.Mvc;

    [Route("[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public object Get()
        {
            return new { msg = "hi" };
        }
    }
}
#endif