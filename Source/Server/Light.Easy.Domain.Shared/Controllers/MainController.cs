namespace Light.Easy.Domain.Shared.Controllers
{
    using Light.Easy.Domain.Common.Context;
    using Microsoft.AspNetCore.Mvc;

    public class MainController : ApiController
    {
        [HttpGet]
        public ActionResult<ContainerContext> Get()
        {
            return this.Ok(ContainerContext.Current);
        }
    }
}
