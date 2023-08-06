namespace Light.Easy.Domain.Web.Mvc
{
    using System.IO;
    using System.Text;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Error;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using static Light.Easy.Domain.Common.Constants;

    [ApiController]
    [Route("[controller]")]

    public class EasyBaseController : ControllerBase
    {
        public const string PathSeparator = "/";

        public const string Id = "{id}";

        // protected EasyPrincipal EasyUser { get; set; }

        public EasyBaseController()
        {
            // this.EasyUser = EasyPrincipal.FromContext(HttpContext);
        }

        protected async Task<string> GetBodyAsync()
        {
            using (StreamReader reader = new StreamReader(this.Request.Body, Encoding.UTF8))
            {
                return await reader.ReadToEndAsync();
            }
        }

        protected string GetFileContent(IFormFile file)
        {
            if (file == null)
            {
                throw new EasyException(ErrorCodes.User.InvalidFile);
            }

            var result = new StringBuilder();

            using (var reader = new StreamReader(file.OpenReadStream()))
            {
                while (reader.Peek() >= 0)
                {
                    result.AppendLine(reader.ReadLine());
                }
            }

            return result.ToString();
        }
    }
}
