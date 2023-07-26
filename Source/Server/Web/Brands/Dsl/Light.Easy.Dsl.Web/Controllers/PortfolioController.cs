namespace Light.Easy.Dsl.Web.Controllers
{
    using Microsoft.AspNetCore.Mvc;

    public class PortfolioController : Controller
    {
        public IActionResult Index()
        {
            return this.View();
        }
    }
}