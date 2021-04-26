namespace Light.Easy.Web.Store.Controllers
{
    using Light.Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    public class EposController : EasyBaseController
    {
        public EposController()
        {

        }

        [HttpPost("send.{format}"), FormatFilter]
        public Task<object> Send(object model)
        {
            return default;
        }
    }
}