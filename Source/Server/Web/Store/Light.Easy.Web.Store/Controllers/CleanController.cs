namespace Light.Easy.Web.Store.Controllers
{
    using Light.Easy.Domain.Messaging.CacheClean;
    using Light.Easy.Domain.Web.Mvc;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    public class CleanController : EasyBaseController
    {
        private readonly IBus bus;

        public CleanController(IBus bus)
        {
            this.bus = bus;
        }

        [HttpPost(nameof(Clean))]
        public async Task Clean()
        {
            await this.bus.Publish<ICacheCleanRequest>(new { });
        }
    }
}