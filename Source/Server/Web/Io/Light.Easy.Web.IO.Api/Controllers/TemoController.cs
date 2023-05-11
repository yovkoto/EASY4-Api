namespace Light.Easy.Web.IO.Api.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    public class TemoController : Controller
    {
        public async Task<IActionResult> Import()
        {
            return View();
        }
    }
}
