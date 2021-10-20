namespace Light.Easy.Web.Otelo.Controllers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Light.Easy.Domain.Common.Extensions;

    [ApiController]
    [Route("[controller]")]
    public class BookingController : Controller
    {
        IBrandContainerService brandService;
        private readonly ILogger<BookingController> logger;

        public BookingController(IBrandContainerService brandService,
            ILogger<BookingController> logger)
        {
            this.brandService = brandService;
            this.logger = logger;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Test() {
            await ((OteloBrandService)this.brandService).Test(null);

            return Ok();
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Initiate(OperationContextTyped<ProcessDTO> context)
        {
            return await EasyWrapper<OrderDTO>.RunAutoAsync<OrderDTO, OperationContextTyped<ProcessDTO>>(async() =>
            {
                context.Principal = EasyPrincipal.FromContext(HttpContext);

                this.logger.LogInformation($"booking by: {context.Principal.Identity.Name}");

                try
                {
                    return await ((OteloBrandService)this.brandService).InitiateAsync(context.Unwrap());
                } catch (Exception ex) {
                    this.logger.LogError($"booking error: {ex.ToDetailedString()}");

                    throw ex;
                }
            },
            context,
            null);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Check(OperationContextTyped<ActivationCheck> context)
        {
            return await EasyWrapper<PreactiveCard>.RunAutoAsync<PreactiveCard, OperationContextTyped<ActivationCheck>>(async () =>
            {
                context.Principal = EasyPrincipal.FromContext(HttpContext);

                this.logger.LogInformation($"check by: {context.Principal.Identity.Name}");


                return await ((OteloBrandService)this.brandService).ActivationCheck(context.Unwrap());
            },
            context,
            null);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Confirm(OperationContextTyped<ProcessConfirmDTO> context)
        {
            return await EasyWrapper<ContractDTO>.RunAutoAsync<ContractDTO, OperationContextTyped<ProcessConfirmDTO>>(async () =>
            {
                context.Principal = EasyPrincipal.FromContext(HttpContext);

                this.logger.LogInformation($"confirm by: {context.Principal.Identity.Name}");

                return await ((OteloBrandService)this.brandService).ConfirmAsync(context.Unwrap());
            },
            context,
            null);
        }
    }
}