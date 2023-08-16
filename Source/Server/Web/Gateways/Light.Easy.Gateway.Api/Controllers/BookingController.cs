namespace Light.Easy.Gateway.Api.Controllers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Domain.Shared.Models.Base;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    [Route("[controller]")]
    [ApiController]
    public class BookingController : ApiController
    {
        private readonly IBookingService bookingService;
        private readonly ILogger logger;
        private readonly ICmSupportCache cmSupportCache;

        public BookingController(
            IBookingService bookingService,
            ILogger<BookingController> logger,
            ICmSupportCache cmSupportCache)
        {
            this.bookingService = bookingService;
            this.logger = logger;

            this.cmSupportCache = cmSupportCache;
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Synchronise([FromBody] OperationContextTyped<ProcessDTO> context)
        {
            return await EasyWrapper<ProcessDTO>.RunAutoAsync<ProcessDTO, OperationContextTyped<ProcessDTO>>(
                async () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                this.logger.LogInformation($"synchronise booking by: {context.Principal.Identity.Name}");

                context.model.Creator = context.Principal.Username;

                var res = await this.bookingService.Auto(context.model);

                try
                {
                    await this.cmSupportCache.Process(context.model);
                }
                catch (System.Exception e)
                {
                    this.logger.LogError(e, "{type} - {message}\n{stackTrace} ", e.GetType().Name, e.Message, e.StackTrace);
                }

                return res;
            },
                context,
                null);
        }

        [HttpPost]
        public async Task<IActionResult> AddDocuemnts([FromBody] OperationContextTyped<OrderDocumentsDTO> context)
        {
            return await EasyWrapper<OrderDTO>.RunAutoAsync<OrderDTO, OperationContextTyped<OrderDocumentsDTO>>(
        async () =>
        {
            context.Principal = EasyPrincipal.FromContext(this.HttpContext);

            this.logger.LogInformation($"AddDocuemnts by: {context.Principal.Identity.Name}");

            return await this.bookingService.AddDocumentsToOrderAsync(context.Unwrap());
        },
        context,
        null);
        }

        [HttpPut]
        [Route("~/[controller]/[action]/history")]
        public async Task<IActionResult> Order([FromBody] OperationContextTyped<OrderHistoryDTO> context)
        {
            return await EasyWrapper<OrderHistoryDTO>.RunAutoAsync<OrderHistoryDTO, OperationContextTyped<OrderHistoryDTO>>(
        async () =>
        {
            context.Principal = EasyPrincipal.FromContext(this.HttpContext);

            this.logger.LogInformation($"Add hsitory: {context.Principal.Identity.Name} - {context.GetModel().OrderId} = {context.GetModel().Type}");

            return await this.bookingService.AddOrderHistory(context.GetModel());
        },
        context,
        null);
        }

        [HttpGet]
        public async Task<IActionResult> Order([FromBody] OperationContextTyped<OrderDocumentsDTO> context)
        {
            return await EasyWrapper<OrderDTO>.RunAutoAsync<OrderDTO, OperationContextTyped<OrderDocumentsDTO>>(
        async () =>
        {
            context.Principal = EasyPrincipal.FromContext(this.HttpContext);

            this.logger.LogInformation($"Get order booking by: {context.Principal.Identity.Name} - {context.GetModel().Id}");

            return await this.bookingService.GetOrderAsync(context.GetModel().Id);
        },
        context,
        null);
        }

        [HttpGet]
        public async Task<IActionResult> Process([FromBody] OperationContextTyped<BaseModel<Guid>> context)
        {
            return await EasyWrapper<ProcessDTO>.RunAutoAsync<ProcessDTO, OperationContextTyped<BaseModel<Guid>>>(
        async () =>
        {
            context.Principal = EasyPrincipal.FromContext(this.HttpContext);

            this.logger.LogInformation($"Get order booking by: {context.Principal.Identity.Name} - {context.GetModel().Id}");

            return await this.bookingService.GetProcessAsync(context.GetModel().Id);
        },
        context,
        null);
        }
    }
}