namespace Light.Easy.Cable.Web.Controllers
{
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;
    using Light.Easy.Cable.Web.Messaging.Messages;
    using System.Collections.Generic;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Cable.BusinessLogic;
    using Microsoft.AspNetCore.Authorization;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data.DTO;
    using System;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Domain.Common.Models;

    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class BookingController : ApiController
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
            return await EasyWrapper<OrderDTO>.RunAutoAsync<OrderDTO, OperationContextTyped<OrderInitiateDTO>>(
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
            return await EasyWrapper<ContractDTO>.RunAutoAsync<ContractDTO, OperationContextTyped<OrderConfirmDTO>>(
                async () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                this.logger.LogInformation($"confirm by: {context.Principal.Identity.Name}");

                return await this.brandService.ConfirmAsync(context.Unwrap());
            },
            context,
            null);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Request(OperationContextTyped<OrderInitiateDTO> context)
        {
            return await EasyWrapper<ContainsErrorResponse>.RunAutoAsync<ContainsErrorResponse, OperationContextTyped<OrderInitiateDTO>>(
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
