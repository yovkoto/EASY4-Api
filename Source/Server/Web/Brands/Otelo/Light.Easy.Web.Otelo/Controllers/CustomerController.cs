namespace Light.Easy.Web.Otelo.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Microsoft.Extensions.Logging;

    [ApiController]
    [Route("{controller}")]
    public class CustomerController : WebStoreController
    {
        IBrandContainerService brandService;
        private readonly ILogger<CustomerController> logger;

        public CustomerController(IBrandContainerService brandService, ILogger<CustomerController> logger)
        {
            this.brandService = brandService;
            this.logger = logger;
        }

        [HttpPost("{action}")]
        public async Task<IActionResult> Login(OperationContextTyped<CustomerLogin> context)
        {
            return await EasyWrapper<ProcessDTO>.RunAuto<ProcessDTO, OperationContextTyped<CustomerLogin>>(() =>
            {
                context.principal = EasyPrincipal.FromContext(HttpContext);

                this.logger.LogInformation($"login for: {context.model.username}");

                return ((OteloBrandService)this.brandService).Login(context.Unwrap()).GetAwaiter().GetResult();
            },
            context,
            null);
        }

        [HttpPut("{msisdn}/{action}")]
        public async Task<IActionResult> Payment(OperationContextTyped<CustomerUpdatePayment> context,
            string msisdn) {
            return await EasyWrapper<Easy.Domain.Data.DTO.PaymentDTO>.RunAuto<Easy.Domain.Data.DTO.PaymentDTO, OperationContextTyped<CustomerUpdatePayment>>(() =>
            {
                context.principal = EasyPrincipal.FromContext(HttpContext);

                return ((OteloBrandService)this.brandService)
                    .UpdatePayment(context.Unwrap()).GetAwaiter().GetResult();
            },
            context,
            null);
        }

        [HttpPut("{msisdn}/{action}")]
        public async Task<IActionResult> Options(OperationContextTyped<AddRemoveOptions> context, string msisdn)
        {
            return await EasyWrapper<Easy.Domain.Data.DTO.PaymentDTO>.RunAuto<Easy.Domain.Data.DTO.PaymentDTO, OperationContextTyped<AddRemoveOptions>>(() =>
            {
                context.principal = EasyPrincipal.FromContext(HttpContext);

                return ((OteloBrandService)this.brandService)
                    .UpdatePayment(context.Unwrap()).GetAwaiter().GetResult();
            },
            context,
            null);
        }

        [HttpPut("{msisdn}/{action}")]
        public async Task<IActionResult> Phone(OperationContextTyped<CustomerUpdatePhone> context, string msisdn)
        {
            return await EasyWrapper<PhoneDTO>.RunAuto<PhoneDTO, OperationContextTyped<CustomerUpdatePhone>>(() =>
            {
                context.principal = EasyPrincipal.FromContext(HttpContext);

                return ((OteloBrandService)this.brandService)
                    .UpdatePhone(context.Unwrap()).GetAwaiter().GetResult();
            },
            context,
            null);
        }

        [HttpPut("{msisdn}/{action}")]
        public async Task<IActionResult> Option(OperationContextTyped<ProcessDTO> context,
            string msisdn)
        {
            return await EasyWrapper<OrderDTO>.RunAuto<OrderDTO, OperationContextTyped<ProcessDTO>>(() =>
            {
                context.principal = EasyPrincipal.FromContext(HttpContext);

                var o = ((OteloBrandService)this.brandService)
                    .OrderAsync(context.Unwrap()).GetAwaiter().GetResult();

                if (o.error != null)
                {
                    return o;
                }

                var c = ((OteloBrandService)this.brandService)
                    .ConfirmAsync(context.Unwrap()).GetAwaiter().GetResult();

                return c;
            },
            context,
            null);
        }

        [HttpPost("{msisdn}/{action}")]
        public async Task<IActionResult> Tariff(OperationContextTyped<ProcessDTO> context,
            string msisdn)
        {
            return await EasyWrapper<OrderDTO>.RunAuto<OrderDTO, OperationContextTyped<ProcessDTO>>(() =>
            {
                context.principal = EasyPrincipal.FromContext(HttpContext);

                return ((OteloBrandService)this.brandService)
                    .OrderAsync(context.Unwrap()).GetAwaiter().GetResult();
            },
            context,
            null);
        }

        [HttpPut("{action}")]
        public async Task<IActionResult> Cancellation(OperationContextTyped<ContractDismissalDTO> context)
        {
            return await EasyWrapper<ContractDismissalDTO>.RunAuto<ContractDismissalDTO, OperationContextTyped<ContractDismissalDTO>>(() =>
            {
                context.principal = EasyPrincipal.FromContext(HttpContext);

                return ((OteloBrandService)this.brandService)
                    .CancellationBnt(context.Unwrap()).GetAwaiter().GetResult();
            },
            context,
            null);
        }

        [HttpPost("{msisdn}/{action}")]
        public async Task<IActionResult> EmailValidation(OperationContextTyped<EmailConfirmation> context)
        {
            return await EasyWrapper<EmailConfirmation>.RunAuto<EmailConfirmation, OperationContextTyped<EmailConfirmation>>(() =>
            {
                context.principal = EasyPrincipal.FromContext(HttpContext);

                return ((OteloBrandService)this.brandService)
                    .EmailValidation(context.Unwrap()).GetAwaiter().GetResult();
            },
            context,
            null);
        }

        //[HttpGet]
        //[Route("promotions")]
        //public async Task<IActionResult> GetPromotions(string market, string retailer)
        //{
        //    return await EasyWrapper<PromotionList>.RunAuto<PromotionList, object>(() =>
        //    {
        //        return ((OteloBrandService)this.brandService).GetPromotionsAsync(OperationContext.CreateInstanceFromHttp(HttpContext, c =>
        //        {
        //            c.model = new Portfolio()
        //            {
        //                market = (EMarket)Enum.Parse(typeof(EMarket), market)
        //            };
        //        })).GetAwaiter().GetResult();
        //    },
        //    null, null);
        //}
    }
}
