#if DEBUG
namespace Light.Easy.Web.EPM.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [Route("[controller]")]
    [ApiController]
    [Authorize(Policy = Policies.Authenticated)]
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