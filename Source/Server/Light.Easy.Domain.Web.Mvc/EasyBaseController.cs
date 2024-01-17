namespace Light.Easy.Domain.Web.Mvc
{
    using System.IO;
    using System.Text;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Web.Mvc.Extensions;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using static Light.Easy.Domain.Common.Constants;

    [ApiController]
    [Route("[controller]")]

    public class EasyBaseController : ControllerBase
    {
        public const string PathSeparator = "/";

        public const string Id = "{id}";

        public EasyPrincipal Principal
        {
            get
            {
                return EasyPrincipal.FromContext(this.HttpContext);
            }
        }

        public EasyBaseController()
        {
        }

        [NonAction]
        public virtual void TryValidateObject(object model, bool clean = false)
        {
            if (clean)
            {
                this.ModelState.Clear();
            }

            this.TryValidateModel(model);
        }

        protected async Task<string> GetBodyAsync()
        {
            using StreamReader reader = new StreamReader(this.Request.Body, Encoding.UTF8);
            return await reader.ReadToEndAsync();
        }

        protected async Task<byte[]> GetFileContentAsByteArray(IFormFile file) => await file.GetBytesAsync();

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
