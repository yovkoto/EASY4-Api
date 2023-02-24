namespace Light.Easy.Domain.Web.Mvc
{
    using Light.Easy.Domain.Security;
    using Microsoft.AspNetCore.Mvc;
    using System.IO;
    using System.Text;
    using System.Threading.Tasks;

    [ApiController]
    [Route("[controller]")]

    public class EasyBaseController : ControllerBase
    {
        public const string PathSeparator = "/";

        public const string Id = "{id}";

        //protected EasyPrincipal EasyUser { get; set; }

        public EasyBaseController()
        {
            //this.EasyUser = EasyPrincipal.FromContext(HttpContext);
        }

        protected async Task<string> GetBodyAsync()
        {
            using (StreamReader reader = new StreamReader(this.Request.Body, Encoding.UTF8))
            {
                return await reader.ReadToEndAsync();
            }
        }
    }
}
