namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Fraud.Abstractions;
    using Light.Easy.Fraud.Domain.Model;
    using Light.Easy.Fraud.Domain.Mongo;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    [ApiController]
    [Route("portal/[controller]")]
    public class FraudController : EasyBaseController
    {
        private readonly IMongoService mongoService;
        private readonly ILogger<FraudController> logger;
        private readonly IFraudService fraudService;

        public FraudController(
            IMongoService mongoService,
            ILogger<FraudController> logger,
            IFraudService fraudService)
        {
            this.mongoService = mongoService;
            this.logger = logger;
            this.fraudService = fraudService;
        }

        [Route("password/[action]")]
        [HttpPost]
        public async Task<IActionResult> Mask(OperationContextTyped<PasswordMaskCreate> context)
        {
            return await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContextTyped<PasswordMaskCreate>>(
                async () =>
                {
                    this.logger.LogInformation($"Mask password: {context.Principal.Identity.Name}");

                    return await this.fraudService.CreateAsync(context);
                },
                context,
                null);
        }

        [Route("password/[action]")]
        [HttpDelete]
        public async Task<IActionResult> Remove(OperationContextTyped<PasswordMaskCreate> context)
        {
            return await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContextTyped<PasswordMaskCreate>>(
                async () =>
                {
                    this.logger.LogInformation($"Delete password: {context.Principal.Identity.Name}");

                    return await this.fraudService.RemoveAsync(context);
                },
                context,
                null);
        }

        [Route("password/[action]")]
        [HttpPost]
        public async Task<IActionResult> Validate(OperationContextTyped<PasswordMaskValidate> context)
        {
            return await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContextTyped<PasswordMaskValidate>>(
                async () =>
                {
                    this.logger.LogInformation($"Validate password: {context.Principal.Identity.Name}");

                    return await this.fraudService.ValidateAsync(context);
                },
                context,
                null);
        }

        [Route("password/[action]")]
        [HttpPost]
        public async Task<IActionResult> CanLogin(OperationContextTyped<PasswordMaskValidate> context)
        {
            return await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContextTyped<PasswordMaskValidate>>(
                async () =>
                {
                    this.logger.LogInformation($"Validate password: {context.Principal.Identity.Name}");

                    return await this.fraudService.CanLoginAsync(context);
                },
                context,
                null);
        }

        [Route("servicepin/check")]
        [HttpPost]
        public async Task<IActionResult> CheckServicePin(OperationContextTyped<PasswordMaskCreate> context)
        {
            return await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContextTyped<PasswordMaskCreate>>(
                async () =>
                {
                    this.logger.LogInformation($"Mask servicepin: {context.Principal.Identity.Name}");

                    return await this.fraudService.ServicepinCheck(context);
                },
                context,
                null);
        }

        [Route("servicepin/mask")]
        [HttpPost]
        public async Task<IActionResult> MaskServicePin(OperationContextTyped<PasswordMaskCreate> context)
        {
            return await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContextTyped<PasswordMaskCreate>>(
                async () =>
                {
                    // ensure it's servicepin.
                    context.GetModel().Type = EPasswordMaskType.ServicePin;

                    this.logger.LogInformation($"Mask servicepin: {context.Principal.Identity.Name}");

                    return await this.fraudService.CreateAsync(context);
                },
                context,
                null);
        }

        [Route("servicepin/validate")]
        [HttpPost]
        public async Task<IActionResult> ValidateServicePin(OperationContextTyped<PasswordMaskValidate> context)
        {
            return await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContextTyped<PasswordMaskValidate>>(
                async () =>
                {
                    // ensure it's servicepin.
                    context.GetModel().Type = EPasswordMaskType.ServicePin;

                    this.logger.LogInformation($"Mask servicepin: {context.Principal.Identity.Name}");

                    return await this.fraudService.ValidateAsync(context);
                },
                context,
                null);
        }

        [Route("password/block")]
        [HttpPost]
        public async Task<IActionResult> Block(OperationContextTyped<MsisdnModel> context)
        {
            return await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContextTyped<MsisdnModel>>(
                async () =>
                {
                    this.logger.LogInformation($"Block msisdn: {context.Principal.Identity.Name} {context.GetModel().Msisdn}");

                    return await this.fraudService.BlockMsisdnAsync(context);
                },
                context,
                null);
        }

        [Route("try/block")]
        [HttpPost]
        public async Task<IActionResult> TryBlockMsisdn(OperationContextTyped<TryBlockModel> context)
        {
            return await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContextTyped<TryBlockModel>>(
                async () =>
                {
                    this.logger.LogInformation($"Try block User: {context.GetModel().Customer.LoginModel.Ecusername}");

                    return await this.fraudService.TryBlockMsisdn(context);
                },
                context,
                null);
        }

        [Authorize(Roles = Roles.PortalAdministrator)]
        [Route("data/[action]/{id}")]
        [HttpDelete]
        public async Task<IActionResult> Delete(string id)
        {
            return await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContextTyped<PasswordMaskCreate>>(
                async () =>
                {
                    this.logger.LogInformation($"Delete password: {id} by {this.User.Identity.Name}");

                    var ctx = new OperationContextTyped<PasswordMaskCreate>()
                    {
                        Model = new PasswordMaskCreate()
                        {
                            Username = id
                        }
                    };

                    return await this.fraudService.RemoveAsync(ctx);
                },
                null,
                null);
        }

        [Route("info/update")]
        [HttpPost]
        public async Task<IActionResult> UpdateFraudInfo(OperationContextTyped<MsisdnModel> context)
        {
            return await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContextTyped<MsisdnModel>>(
                async () =>
                {
                    return await this.fraudService.UpdateFraudInfo(context);
                },
                context,
                null);
        }

        [Route("info/blocked")]
        [HttpPost]
        public async Task<IActionResult> IsDealerBlocked(OperationContextTyped<FraudEntity> context)
        {
            return await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContextTyped<FraudEntity>>(
                async () =>
                {
                    return await this.fraudService.IsDealerBlocked(context);
                },
                context,
                null);
        }

        [Authorize(Roles = Roles.PortalAdministrator)]
        [Route("data/[action]")]
        [HttpGet]
        public async Task<IActionResult> List()
        => await EasyWrapper<EasyList<CustomerPasswordMG>>.RunAutoAsync<EasyList<CustomerPasswordMG>, object>(
            async () =>
            {
                return new EasyList<CustomerPasswordMG>(await this.fraudService.List());
            }, null, null);

        [Route("wrong/atempts/reset")]
        [HttpPost]
        public async Task<IActionResult> ResetWrongAttemptsCounter(OperationContextTyped<MsisdnModel> context)
        {
            return await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContextTyped<MsisdnModel>>(
                async () =>
                {
                    return await this.fraudService.ResetWrongAttemptsCounter(context);
                },
                context,
                null);
        }
    }
}
