using Microsoft.AspNetCore.Mvc;

namespace Light.Easy.Web.EPM.Api.Controllers
{
    [Route("api/[controller]")]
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
