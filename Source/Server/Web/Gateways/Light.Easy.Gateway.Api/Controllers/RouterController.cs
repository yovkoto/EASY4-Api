namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Controllers;
    using Microsoft.AspNetCore.Mvc;

    [Route("e3/[controller]")]
    [ApiController]
    public class RouterController : ApiController
    {
        [HttpPost]
        public IActionResult Post(OperationContext operation)
        {
            var pr = EasyPrincipal.FromContext(Request.HttpContext);

            return Ok("user is " + pr.Identity.Name);
        }
    }
}
