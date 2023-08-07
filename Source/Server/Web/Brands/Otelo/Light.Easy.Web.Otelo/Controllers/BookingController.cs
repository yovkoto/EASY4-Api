namespace Light.Easy.Web.Otelo.Controllers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Domain.Shared.Models.Base;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class BookingController : ApiController
    {
        IBrandContainerService brandService;
        private readonly ILogger<BookingController> logger;

        public BookingController(
            IBrandContainerService brandService,
            ILogger<BookingController> logger)
        {
            this.brandService = brandService;
            this.logger = logger;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Test()
        {
            await ((OteloBrandService)this.brandService).Test(null);

            return this.Ok();
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Initiate(OperationContextTyped<OrderInitiateDTO> context)
        {
            return await EasyWrapper<OrderDTO>.RunAutoAsync<OrderDTO, OperationContextTyped<OrderInitiateDTO>>(
                async() =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                this.logger.LogInformation($"booking by : {context.Principal.Identity.Name}");

                return await this.brandService.InitiateAsync(context.Unwrap());
            },
                null,
                null);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Check(OperationContextTyped<ActivationCheck> context)
        {
            return await EasyWrapper<PreactiveCard>.RunAutoAsync<PreactiveCard, OperationContextTyped<ActivationCheck>>(
                async () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                this.logger.LogInformation($"check by: {context.Principal.Identity.Name}");

                return await ((OteloBrandService)this.brandService).ActivationCheck(context.Unwrap());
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

                return await ((OteloBrandService)this.brandService).ConfirmAsync(context.Unwrap());
            },
                context,
                null);
        }
    }
}