namespace WebTesterMvc.Areas.Main.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.SignalR;
    using WebTesterMvc.Hubs;

    [Area("Main")]
    public class StoreController : Controller
    {
        private readonly IHubContext<StoreHub> hubContext;

        public StoreController(IHubContext<StoreHub> hubContext)
        {
            this.hubContext = hubContext;
        }

        public IActionResult Index()
        {
            return this.View();
        }

        // [HttpPost]
        // public IActionResult PublishPortfolio() {
        //    this._hubContext.Clients.All.SendAsync("ReceivePortfolio",
        //        JsonConvert.SerializeObject());
        //    return Ok();
        // }
    }
}