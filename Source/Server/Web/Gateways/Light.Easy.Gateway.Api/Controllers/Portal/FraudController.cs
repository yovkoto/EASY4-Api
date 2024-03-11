using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Security;
using Light.Easy.Domain.Shared.Utils;
using Light.Easy.Domain.Shared.Utils.Mongo;
using Light.Easy.Domain.Web.Mvc;
using Light.Easy.Fraud.Abstractions;
using Light.Easy.Fraud.Domain.Model;
using Light.Easy.Web.AM.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace Light.Easy.Gateway.Api.Controllers
{
    using Easy.Domain.Common.Enums;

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

        [Route("msisdn/canlogin")]
        [HttpPost]
        public async Task<IActionResult> CanLoginMsisdn(OperationContextTyped<MsisdnModel> context)
        {
            return await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContextTyped<MsisdnModel>>(
                async () =>
                {
                    this.logger.LogInformation($"Can login msisdn: {context.Principal.Identity.Name} {context.GetModel().Msisdn}");

                    return await this.fraudService.CanLoginMsisdnAsync(context);
                },
                context,
                null);
        }

        [Route("msisdn/block")]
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

        //[Route("msisdn/block/{msisdn}")]
        //[HttpDelete]
        //public async Task<IActionResult> UnBlock(string msisdn)
        //{
        //    var context = new OperationContext()
        //    {
        //        Model = new PasswordMaskCreate()
        //        {
        //            Username = msisdn
        //        }
        //    };

        //    return await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContextTyped<MsisdnModel>>(
        //        async () =>
        //        {
        //            this.logger.LogInformation($"Block msisdn: {context.Principal.Identity.Name} {context.GetModel().Msisdn}");

        //            return await this.fraudService.RemoveAsync(context);
        //        },
        //        context,
        //        null);
        //}
    }
}
