namespace Light.Easy.Cable.Web.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cable.BusinessLogic;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System;
    using Light.Easy.Domain.Web.Mvc;

    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class BookingController : EasyBaseController
    {
        private readonly IBrandContainerService brandService;
        private readonly ILogger logger;
        private readonly IBus bus;

        public BookingController(
            IBrandContainerService brandService,
            ILogger<BookingController> logger, IBus bus)
        {
            this.brandService = brandService;
            this.logger = logger;
            this.bus = bus;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Initiate([FromBody] OperationContextTyped<OrderInitiateDTO> context)
        {
            return await EasyWrapper<OrderDTO>.RunAutoAsync(
                async () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                this.logger.LogInformation($"initiate by: {context.Principal.Identity.Name}");

                return await this.brandService.InitiateAsync(context.Unwrap());
            },
                context,
                null);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Confirm(OperationContextTyped<OrderConfirmDTO> context)
        {
            return await EasyWrapper<ContractDTO>.RunAutoAsync(
                async () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                this.logger.LogInformation($"confirm by: {context.Principal.Identity.Name} with orderId: {context.GetModel().OrderId}");

                return await this.brandService.ConfirmAsync(context.Unwrap());
            },
                context,
                null);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Request(OperationContextTyped<OrderInitiateDTO> context)
        {
            return await EasyWrapper<BaseWrapperResponse>.RunAutoAsync(
                async () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                this.logger.LogInformation($"confirm by: {context.Principal.Identity.Name}");

                return await ((CableBrandService)this.brandService).GetRequest(context.Unwrap());
            },
                context,
                null);
        }
    }
}
