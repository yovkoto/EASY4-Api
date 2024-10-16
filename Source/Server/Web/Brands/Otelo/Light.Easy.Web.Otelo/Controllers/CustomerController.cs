namespace Light.Easy.Web.Otelo.Controllers
{
    using Domain.Model;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using Light.Easy.Web.Otelo.Domain.Model.Consent;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Light.Easy.Web.Otelo.Domain.Model.Mnp;
    using Light.Easy.Web.Otelo.Domain.Response;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using Light.Easy.Domain.Common.Interfaces;

    [Authorize(Policy = Policies.Authenticated)]
    public class CustomerController : EasyBaseController
    {
        private readonly ILogger<CustomerController> logger;
        private readonly BusinessLogic.Abstractions.ICustomerService customerService;
        private readonly IBrandContainerService brandService;

        public CustomerController(
            IBrandContainerService brandService,
            BusinessLogic.Abstractions.ICustomerService customerService,
            ILogger<CustomerController> logger)
        {
            this.brandService = brandService;
            this.customerService = customerService;
            this.logger = logger;
        }

        /// <summary>
        /// Get SMS from Magma API so we can login existing customer.
        /// </summary>
        /// <param name="context">Context holding <see cref="CustomerLogin"/>.</param>
        /// <returns><see cref="Mtan"/>.</returns>
        [HttpPost("[action]")]
        public async Task<IActionResult> CreateTan(OperationContextTyped<CustomerLogin> context)
        {
            return await EasyWrapper<Mtan>.RunAuto(
                () =>
                {
                    context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                    this.logger.LogInformation($"mtan for: {context.GetModel().Username}");

                    return ((OteloBrandService)this.brandService).CreateTanAsync(context.Unwrap()).GetAwaiter().GetResult().Data;
                },
                context,
                null);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> ValidateTan(OperationContextTyped<CustomerLogin> context)
        {
            return await EasyWrapper<ProcessDTO>.RunAuto(
                () =>
                {
                    context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                    this.logger.LogInformation($"magma auth token for: {context.GetModel().Username} {context.GetModel().Mtan}");

                    return ((OteloBrandService)this.brandService).ContinueWithTanAsync(context.Unwrap().Apply<CustomerLogin>((x) => { x.Type = Easy.Domain.Common.Enums.ECustomerLoginType.mtan; })).GetAwaiter().GetResult();
                },
                context,
                null);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> SkipLogin(OperationContextTyped<CustomerLogin> context)
        {
            return await EasyWrapper<ContainsError>.RunAuto(
                () =>
                {
                    context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                    this.logger.LogInformation($"Skip tan for: {context.GetModel().Username}");

                    return ((OteloBrandService)this.brandService).SkipLoginAsync(context.Unwrap().Apply<CustomerLogin>((x) => { x.Type = Easy.Domain.Common.Enums.ECustomerLoginType.skipTan; })).GetAwaiter().GetResult();
                },
                context,
                null);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> SkipValidate(OperationContextTyped<CustomerLogin> context)
        {
            return await EasyWrapper<OteloBaseResponse>.RunAuto(
                () =>
                {
                    context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                    this.logger.LogInformation($"Skip tan for: {context.GetModel().Username}");

                    return ((OteloBrandService)this.brandService).ContinueSkipAsync(context.Unwrap().Apply<CustomerLogin>((x) => { x.Type = Easy.Domain.Common.Enums.ECustomerLoginType.skipTan; })).GetAwaiter().GetResult();
                },
                context,
                null);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Login(OperationContextTyped<CustomerLogin> context)
        {
            return await EasyWrapper<ProcessDTO>.RunAuto(
                () =>
                {
                    context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                    this.logger.LogInformation($"login for: {context.GetModel().Username}");

                    return ((OteloBrandService)this.brandService).Login(context.Unwrap()).GetAwaiter().GetResult();
                },
                context,
                null);
        }

        [HttpPut("{msisdn}/[action]")]
        public async Task<IActionResult> Payment(
            OperationContextTyped<CustomerUpdatePayment> context,
            string msisdn)
        {
            return await EasyWrapper<PaymentDTO>.RunAuto(
                () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                return ((OteloBrandService)this.brandService)
                    .UpdatePayment(context.Unwrap()).GetAwaiter().GetResult();
            },
                context,
                null);
        }

        [HttpPut("{msisdn}/[action]")]
        public async Task<IActionResult> Phone(
            OperationContextTyped<CustomerUpdatePhone> context,
            string msisdn)
        {
            return await EasyWrapper<PhoneDTO>.RunAuto(
                () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                return ((OteloBrandService)this.brandService)
                    .UpdatePhone(context.Unwrap()).GetAwaiter().GetResult();
            },
                context,
                null);
        }

        [HttpPost("{msisdn}/options")]
        public async Task<IActionResult> Options(
            OperationContextTyped<OrderInitiateDTO> context,
            string msisdn)
        {
            return await EasyWrapper<OrderDTO>.RunAuto(
                () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                return ((OteloBrandService)this.brandService)
                    .InitiateAsync(context.Unwrap()).GetAwaiter().GetResult();
            },
                context,
                null);
        }

        [HttpPut("{msisdn}/options")]
        public async Task<IActionResult> OptionsConfirm(
            OperationContextTyped<OrderConfirmDTO> context,
            string msisdn)
        {
            return await EasyWrapper<ContractDTO>.RunAuto<ContractDTO, OperationContextTyped<OrderConfirmDTO>>(
                () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                return ((OteloBrandService)this.brandService)
                    .ConfirmAsync(context.Unwrap()).GetAwaiter().GetResult();
            },
                context,
                null);
        }

        [HttpPost("{msisdn}/[action]")]
        public async Task<IActionResult> Tariff(
            OperationContextTyped<OrderInitiateDTO> context,
            string msisdn)
        {
            return await EasyWrapper<OrderDTO>.RunAuto<OrderDTO, OperationContextTyped<OrderInitiateDTO>>(
                () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                return ((OteloBrandService)this.brandService)
                    .InitiateAsync(context.Unwrap()).GetAwaiter().GetResult();
            },
                context,
                null);
        }

        [HttpPut("{msisdn}/tariff/confirm")]
        public async Task<IActionResult> TariffConfirm(
            OperationContextTyped<OrderConfirmDTO> context,
            string msisdn)
        {
            return await EasyWrapper<ContractDTO>.RunAuto<ContractDTO, OperationContextTyped<OrderConfirmDTO>>(
                () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                return ((OteloBrandService)this.brandService)
                    .ConfirmAsync(context.Unwrap()).GetAwaiter().GetResult();
            },
                context,
                null);
        }

        [HttpPut("[action]")]
        public async Task<IActionResult> Cancellation(OperationContextTyped<ContractDismissalDTO> context)
        {
            return await EasyWrapper<ContractDismissalDTO>.RunAuto<ContractDismissalDTO, OperationContextTyped<ContractDismissalDTO>>(
                () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                return ((OteloBrandService)this.brandService)
                    .CancellationBnt(context.Unwrap()).GetAwaiter().GetResult();
            },
                context,
                null);
        }

        [HttpGet]
        [Route("consents")]
        public async Task<IActionResult> GetConsents(string market)
        {
            return await EasyWrapper<ConsentsModel>.RunAuto<ConsentsModel, object>(
                () =>
            {
                return ((OteloBrandService)this.brandService).GetConsents(OperationContext.CreateInstanceFromHttp(this.HttpContext));
            },
                null, null);
        }

        [HttpPatch]
        [Route("{msisdn}/consents")]
        public async Task<IActionResult> PatchConsents(
            OperationContextTyped<CustomerConsentsUpdate> context,
            string msisdn)
        {
            return await EasyWrapper<EmptyDTO>.RunAuto<EmptyDTO, OperationContextTyped<CustomerConsentsUpdate>>(
                () =>
            {
                return ((OteloBrandService)this.brandService)
                    .UpdateConsents(context.UnwrapTypedClient(this.HttpContext, msisdn)).GetAwaiter().GetResult();
            },
                context,
                null);
        }

        [HttpPost("{msisdn}/topup/single")]
        public async Task<IActionResult> CreateSingle(
            OperationContextTyped<TopupSingleCreate> context,
            string msisdn)
            => await EasyWrapper<EmptyDTO>.RunAuto<EmptyDTO, OperationContextTyped<TopupSingleCreate>>(
                () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);
                return ((OteloBrandService)this.brandService)
                    .CreateTopupSingle(context.UnwrapTypedClient(this.HttpContext, msisdn)).GetAwaiter().GetResult();
            },
                context,
                null);

        [HttpPut("{msisdn}/topup/auto")]
        public async Task<IActionResult> UpdateAuto(
            OperationContextTyped<TopupAutoUpdate> context,
            string msisdn)
            => await EasyWrapper<EmptyDTO>.RunAuto<EmptyDTO, OperationContextTyped<TopupAutoUpdate>>(
                () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);
                return ((OteloBrandService)this.brandService)
                    .UpdateTopupAuto(context.UnwrapTypedClient(this.HttpContext, msisdn)).GetAwaiter().GetResult();
            },
                context,
                null);

        [HttpDelete("{msisdn}/topup/auto")]
        public async Task<IActionResult> DeleteAuto(
            OperationContext context,
            string msisdn)
            => await EasyWrapper<EmptyDTO>.RunAuto<EmptyDTO, OperationContext>(
                () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);
                return ((OteloBrandService)this.brandService)
                    .DeleteTopupAuto(context.UnwrapClient(this.HttpContext, msisdn)).GetAwaiter().GetResult();
            },
                context,
                null);

        [HttpPost("[action]")]
        public async Task<IActionResult> EmailValidation(OperationContextTyped<EmailConfirmation> context)
        {
            return await EasyWrapper<EmailConfirmation>.RunAuto<EmailConfirmation, OperationContextTyped<EmailConfirmation>>(
                () =>
            {
                return ((OteloBrandService)this.brandService)
                    .EmailValidation(context.UnwrapTypedClient(this.HttpContext, context.ClientContext.ClientId)).GetAwaiter().GetResult();
            },
                context,
                null);
        }

        [HttpPut("email/update")]
        public async Task<IActionResult> UpdateEmail(OperationContextTyped<UpdateEmail> context)
        {
            return await EasyWrapper<EmailConfirmation>.RunAuto<UpdateEmail, OperationContextTyped<UpdateEmail>>(
                () =>
                {
                    return ((OteloBrandService)this.brandService)
                        .UpdateEmail(context.UnwrapTypedClient(this.HttpContext, context.ClientContext.ClientId)).GetAwaiter().GetResult();
                },
                context,
                null);
        }

        [HttpGet("{msisdn}/mnp-check")]
        public async Task<IActionResult> CheckMnpStatus(string msisdn)
        {
            return await EasyWrapper<MnpStatusSummary>.RunAuto<MnpStatusSummary, object>(
                () =>
            {
                var res = ((OteloBrandService)this.brandService)
                    .CheckMnpStatus(OperationContext.CreateInstanceFromHttp(this.HttpContext), msisdn).GetAwaiter().GetResult();

                return res;
            },
                null,
                null);
        }

        [HttpPost("{msisdn}/bew-print")]
        public async Task<IActionResult> PrintBEW(OperationContextTyped<BEWprintRequestModel> context, string msisdn)
        {
            return await EasyWrapper<object>.RunAuto<object, object>(
                () =>
                {
                    var res = ((OteloBrandService)this.brandService)
                        .PrintBEW(context, msisdn).GetAwaiter().GetResult();

                    return res;
                },
                null,
                null);
        }
    }
}
