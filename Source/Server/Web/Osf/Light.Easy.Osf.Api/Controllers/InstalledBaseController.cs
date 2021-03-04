namespace Light.Easy.Osf.Api.Controllers
{
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("api/[controller]")]
    public class InstalledBaseController : ControllerBase
    {
        public InstalledBaseController()
        {

        }

        [HttpGet]
        public async Task<object> Get()
        {
            return default;
        }
    }
}
