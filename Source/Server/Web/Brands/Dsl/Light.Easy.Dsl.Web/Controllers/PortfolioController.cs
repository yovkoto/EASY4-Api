using Microsoft.AspNetCore.Mvc;

namespace Light.Easy.Dsl.Web.Controllers
{
    public class PortfolioController : Controller
    {
        public IActionResult Index()
        {
            return this.View();
        }
    }
}