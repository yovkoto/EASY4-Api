namespace Light.Easy.Osf.Api.Controllers
{
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.SessionModels;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [ApiController]
    [Route("api/[controller]")]
    public class SessionController : ControllerBase
    {
        private readonly ISessionService sessionService;

        public SessionController(ISessionService sessionService)
        {
            this.sessionService = sessionService;
        }

        [HttpPost(nameof(FindSession))]
        public async Task<object> FindSession([FromBody] RequestObj input)
            => await this.sessionService.FindSession(input);

        [HttpPost(nameof(SetSession))]
        public async Task<object> SetSession([FromBody] RequestObj input)
            => await this.sessionService.SetSession(input);
    }
}
