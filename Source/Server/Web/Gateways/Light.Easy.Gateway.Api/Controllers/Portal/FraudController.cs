using Light.Easy.Domain.Common.Models;
using Light.Easy.Domain.Security;
using Light.Easy.Domain.Shared.Error;
using Light.Easy.Domain.Shared.Utils;
using Light.Easy.Domain.Shared.Utils.Mongo;
using Light.Easy.Domain.Web.Mvc;
using Light.Easy.Fraud.Abstractions;
using Light.Easy.Fraud.Domain.Model;
using Light.Easy.Gateway.Domain.Support.RequestsBasic;
using Light.Easy.Models.DTO.Booking;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Threading.Tasks;
using static Light.Easy.Domain.Common.Constants;

namespace Light.Easy.Gateway.Api.Controllers
{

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
    }
 }
