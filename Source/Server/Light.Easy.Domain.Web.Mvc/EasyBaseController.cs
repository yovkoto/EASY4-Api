namespace Light.Easy.Domain.Web.Mvc
{
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("[controller]")]
    public class EasyBaseController : ControllerBase
    {
        public const string PathSeparator = "/";

        public const string Id = "{id}";
    }
}
