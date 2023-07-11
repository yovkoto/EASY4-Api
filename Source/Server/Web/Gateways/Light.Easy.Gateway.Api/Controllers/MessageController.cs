namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Gateway.Api.Hubs;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.SignalR;
    using System;
    using System.Threading;
    using System.Threading.Tasks;

    [ApiController]
    [Route("[controller]")]
    public class MessageController : Controller
    {
        private readonly IHubContext<MainHub> _mainHub;
        public MessageController(IHubContext<MainHub> mainHub)
        {
            _mainHub = mainHub;
        }

        [HttpPost]
        [Route("create/message")]
        public async Task<IActionResult> Create([FromBody] string messagePost)
        {
            Timer timer = new Timer(async (_) =>
            {
                string currentDate = DateTime.Now.ToString();
                await _mainHub.Clients.All.SendAsync("sendToReact", currentDate);
            }, null, TimeSpan.Zero, TimeSpan.FromSeconds(10));

            var response = new
            {
                Status = "Ok"
            };

            return Ok(response);
        }
    }
    public class MessagePost
    {
        public virtual string Message { get; set; }
    }
}
