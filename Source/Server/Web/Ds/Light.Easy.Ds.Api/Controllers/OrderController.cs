namespace Light.Easy.Ds.Api.Controllers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Ds.BusinessLogic.Abstractions;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using static Light.Easy.Domain.Common.Constants;

    [Route("[controller]/[action]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class OrderController : EasyBaseController
    {
        private readonly IOrderService orderService;
        private readonly ILogger<OrderController> logger;
        private readonly IBus bus;

        public OrderController(
            IOrderService orderService,
            ILogger<OrderController> logger,
            IBus bus)
        {
            this.orderService = orderService;
            this.logger = logger;
            this.bus = bus;
        }

        [HttpGet("{orderId}")]
        public async Task<IActionResult> Zip(Guid orderId)
        {
            try
            {
                var zipFile = await this.orderService.Zip(orderId);

                var client = this.bus.CreateRequestClient<SetDigitalSignArchiveDownloadedRequest>();
                var req = client.Create(new SetDigitalSignArchiveDownloadedRequest { OrderId = orderId, Downloaded = DateTime.Now });

                var response = await req.GetResponse<SetDigitalSignArchiveDownloadedRequest>();
                return this.File(zipFile, HttpContentType.ApplicationZip);
            }
            catch
            {
                this.logger.LogError($"Failed to download: archive-{orderId.ToString().ToLower()}.json");
            }

            return this.NotFound();
        }
    }
}
