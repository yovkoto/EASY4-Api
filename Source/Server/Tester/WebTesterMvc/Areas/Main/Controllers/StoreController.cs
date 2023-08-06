namespace WebTesterMvc.Areas.Main.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.SignalR;
    using WebTesterMvc.Hubs;

    [Area("Main")]
    public class StoreController : Controller
    {
        private readonly IHubContext<StoreHub> _hubContext;

        public StoreController(IHubContext<StoreHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public IActionResult Index()
        {
            return View();
        }

        // [HttpPost]
        // public IActionResult PublishPortfolio() {
        //    this._hubContext.Clients.All.SendAsync("ReceivePortfolio",
        //        JsonConvert.SerializeObject());
        //    return Ok();
        // }
    }
}