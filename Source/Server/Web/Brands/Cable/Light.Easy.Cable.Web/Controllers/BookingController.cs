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
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Domain.Common.Configuration;
    using Microsoft.AspNetCore.Http;
    using OfficeOpenXml;
    using System.Linq;

    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class BookingController : EasyBaseController
    {
        private readonly IBrandContainerService brandService;
        private readonly IBookingService bookingService;
        private readonly ILogger logger;
        private readonly IBus bus;

        public BookingController(
            IBrandContainerService brandService,
            IBookingService bookingService,
            ILogger<BookingController> logger, IBus bus)
        {
            this.brandService = brandService;
            this.bookingService = bookingService;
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

        [HttpPost("[action]")]
        [AllowAnonymous]
        public async Task<IActionResult> ImportOrderStateCableExcelFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return this.BadRequest("File not selected or empty");
            }

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var stream = file.OpenReadStream())
            using (var package = new ExcelPackage(stream))
            {
                var worksheet = package.Workbook.Worksheets[0];

                var cellValues = worksheet.Cells.Skip(6).ToList();
                var s = this.bookingService.ImportOrderStateCable(cellValues);

                return this.Ok();
            }
        }

        [HttpGet("[action]")]
        [AllowAnonymous]
        public async Task<IActionResult> Get()
        {
            var data = await this.bookingService.Get();

            if (data == null)
            {
                return this.NotFound("Table is empty");
            }

            return this.Ok(data);
        }
    }
}
