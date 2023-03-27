namespace Light.Easy.Domain.Shared.Controllers
{
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Shared;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    public class MainController : ApiController
    {
        [HttpGet]
        public ActionResult<ContainerContext> Get()
        {
            return this.Ok(ContainerContext.Current);
        }

        [HttpGet("auth/info")]
        [AllowAnonymous]
        public IActionResult AuthorizationInfo()
        {
            var res = AuthorizationObserver.GetInfo();
            return new JsonResult(res);
        }

    }
}
