namespace Light.Easy.Web.Gateway.Controllers
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Controllers;
    using Microsoft.AspNetCore.Mvc;

    [Route("e3/[controller]")]
    [ApiController]
    public class RouterController : ApiController
    {
        public IActionResult Post(OperationContext operation)
        {
            return Ok();
        }
    }
}
