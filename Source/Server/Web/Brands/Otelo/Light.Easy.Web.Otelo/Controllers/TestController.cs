namespace Light.Easy.Web.Otelo.Controllers
{
    using Microsoft.AspNetCore.Mvc;

    [Route("{controller}")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public string Get()
        {
            return "works";
        }
    }
}
