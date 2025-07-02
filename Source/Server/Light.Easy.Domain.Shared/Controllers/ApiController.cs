namespace Light.Easy.Domain.Shared.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using System.IO;
    using System.Text;
    using System.Threading.Tasks;

    [ApiController]
    [Route("[controller]")]
    public abstract class ApiController : ControllerBase
    {
        public const string PathSeparator = "/";
        public const string Id = "{id}";

        protected async Task<string> GetBodyAsync()
        {
            using (StreamReader reader = new StreamReader(this.Request.Body, Encoding.UTF8))
            {
                return await reader.ReadToEndAsync();
            }
        }
    }
}
