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
                    this.logger.LogInformation($"Mask password: {context.Principal.Identity.Name}");

                    return await this.fraudService.RemoveAsync(context);
                },
                context,
                null);
        }

        [Route("password/[action]")]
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
        /*
        public class CustomerController : EasyBaseController
        {
            private readonly IConfiguration configuration;
            private readonly IMongoService mongoService;
            private string mongoConnectionString;

            public CustomerController(IConfiguration configuration, IMongoService mongoService)
            {
                this.configuration = configuration;
                this.mongoService = mongoService;
                this.mongoConnectionString = configuration.GetValue<string>("Easy:Global:Bus:Repository:Url");
            }

            [HttpGet]
            [Route("[action]/{username}/{brandKey}")]
            public async Task<IActionResult> LoginIsBlocked(string username, string brandKey)
            {
                var propertyInfo = typeof(CustomerLoginEntity).GetProperty("Username");
                var res = await this.mongoService.GetEntityByPropertyAsync<CustomerLoginEntity>(this.mongoConnectionString, typeof(CustomerLoginEntity).Name, propertyInfo, username);

                if (res == null)
                {
                    return this.Ok(false);
                }
                else
                {
                    var vodafoneTime = DateTime.UtcNow - res.VodafoneBlockTime;
                    var dslTime = DateTime.UtcNow - res.DSLBlockTime;
                    var oteloTime = DateTime.UtcNow - res.OteloBlockTime;

                    if ((res.LoginCounterOtelo > 2 && brandKey == BrandKeys.Otelo && oteloTime.TotalMinutes <= 10)
                       || (res.LoginCounterDSL > 2 && brandKey == BrandKeys.Dsl && dslTime.TotalMinutes <= 10)
                       || (res.LoginCounterVf > 2 && brandKey == BrandKeys.Vodafone && vodafoneTime.TotalMinutes <= 10))
                    {
                        return this.Ok(true);
                    }
                    else
                    {
                        return this.Ok(false);
                    }
                }
            }

            [HttpPost]
            [Route("[action]")]
            public async Task<IActionResult> ClearCustomerLoginDataMongo(OperationContextTyped<CustomerLoginLogBase> context)
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);
                var propertyInfo = typeof(CustomerLoginEntity).GetProperty(nameof(context.Principal.Username));
                var res = await this.mongoService.DeleteEntityByPropertyAsync<CustomerLoginEntity>(this.mongoConnectionString, typeof(CustomerLoginEntity).Name, propertyInfo, context.Principal.Username);
                return this.Ok(res);
            }

            [HttpPost]
            [Route("[action]")]
            public async Task<IActionResult> CustomerLoginLog(OperationContextTyped<CustomerLogModel> context)
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);
                context.Unwrap();
                var req = context.GetModel();
                var model = new CustomerLoginEntity();
                var propertyInfo = typeof(CustomerLoginEntity).GetProperty("Username");
                var res = await this.mongoService.GetEntityByPropertyAsync<CustomerLoginEntity>(this.mongoConnectionString, typeof(CustomerLoginEntity).Name, propertyInfo, context.Principal.Username);

                if (res == null)
                {
                    if (req.CurrentBrand == BrandKeys.Vodafone)
                    {
                        model.LoginCounterVf = 1;
                    }
                    else if (req.CurrentBrand == BrandKeys.Dsl)
                    {
                        model.LoginCounterDSL = 1;
                    }
                    else if (req.CurrentBrand == BrandKeys.Otelo)
                    {
                        model.LoginCounterOtelo = 1;
                    };

                    model.Username = context.Principal.Username;
                    await this.mongoService.SaveEntity<CustomerLoginEntity>(this.mongoConnectionString, model);
                    return this.Ok();
                }
                else
                {
                    var temp = res;
                    var updateDefinition = Builders<CustomerLoginEntity>.Update.Combine();
                    var vodafoneTime = DateTime.UtcNow - temp.VodafoneBlockTime;
                    var dslTime = DateTime.UtcNow - temp.DSLBlockTime;
                    var oteloTime = DateTime.UtcNow - temp.OteloBlockTime;

                    if ((temp.LoginCounterOtelo == 2 && req.CurrentBrand == BrandKeys.Otelo)
                        || (temp.LoginCounterDSL == 2 && req.CurrentBrand == BrandKeys.Dsl)
                        || (temp.LoginCounterVf == 2 && req.CurrentBrand == BrandKeys.Vodafone))
                    {
                        if (req.CurrentBrand == BrandKeys.Vodafone)
                        {
                            temp.VodafoneBlockTime = DateTime.UtcNow;
                            temp.LoginCounterVf++;
                            updateDefinition = Builders<CustomerLoginEntity>.Update
                                .Set(c => c.VodafoneBlockTime, temp.VodafoneBlockTime)
                                .Set(c => c.LoginCounterVf, temp.LoginCounterVf++);
                        }
                        else if (req.CurrentBrand == BrandKeys.Otelo)
                        {
                            temp.OteloBlockTime = DateTime.UtcNow;
                            temp.LoginCounterOtelo++;
                            updateDefinition = Builders<CustomerLoginEntity>.Update
                                .Set(c => c.OteloBlockTime, temp.OteloBlockTime)
                                .Set(c => c.LoginCounterOtelo, temp.LoginCounterOtelo++);
                        }
                        else if (req.CurrentBrand == BrandKeys.Dsl)
                        {
                            temp.DSLBlockTime = DateTime.UtcNow;
                            temp.LoginCounterDSL++;
                            updateDefinition = Builders<CustomerLoginEntity>.Update
                                .Set(c => c.DSLBlockTime, temp.DSLBlockTime)
                                .Set(c => c.LoginCounterDSL, temp.LoginCounterDSL++);
                        }

                        await this.mongoService.SaveExistingEntity<CustomerLoginEntity>(this.mongoConnectionString, updateDefinition, typeof(CustomerLoginEntity).Name, temp.Id);

                        return this.StatusCode(Convert.ToInt32(HttpStatusCode.InternalServerError),
                            new EasyException(ErrorCodes.Container.Gateway.CustomerLoginIsBlocked, "Too many failed attemps. The existing customer login in is temporarily blocked for 10 minutes."));
                    }
                    else if ((temp.LoginCounterOtelo > 2 && req.CurrentBrand == BrandKeys.Otelo && oteloTime.TotalMinutes <= 10)
                        || (temp.LoginCounterDSL > 2 && req.CurrentBrand == BrandKeys.Dsl && dslTime.TotalMinutes <= 10)
                        || (temp.LoginCounterVf > 2 && req.CurrentBrand == BrandKeys.Vodafone && vodafoneTime.TotalMinutes <= 10))
                    {
                        return this.StatusCode(Convert.ToInt32(HttpStatusCode.InternalServerError), new EasyException(ErrorCodes.Container.Gateway.CustomerLoginIsBlocked, "Too many failed attemps. The existing customer login is temporarily blocked for 10 minutes."));
                    }
                    else
                    {
                        if (req.CurrentBrand == BrandKeys.Vodafone)
                        {
                            if (vodafoneTime.TotalMinutes > 10 && temp.VodafoneBlockTime != DateTime.MinValue)
                            {
                                temp.LoginCounterVf = 0;
                                temp.VodafoneBlockTime = DateTime.MinValue;
                            }

                            temp.LoginCounterVf += 1;
                            updateDefinition = Builders<CustomerLoginEntity>.Update
                                .Set(c => c.LoginCounterVf, temp.LoginCounterVf)
                                .Set(c => c.VodafoneBlockTime, temp.VodafoneBlockTime);

                        }
                        else if (req.CurrentBrand == BrandKeys.Dsl)
                        {
                            if (dslTime.TotalMinutes > 10 && temp.DSLBlockTime != DateTime.MinValue)
                            {
                                temp.LoginCounterDSL = 0;
                                temp.DSLBlockTime = DateTime.MinValue;
                            }

                            temp.LoginCounterDSL += 1;
                            updateDefinition = Builders<CustomerLoginEntity>.Update
                                .Set(c => c.LoginCounterDSL, temp.LoginCounterDSL)
                                .Set(c => c.DSLBlockTime, temp.DSLBlockTime);
                        }
                        else if (req.CurrentBrand == BrandKeys.Otelo)
                        {
                            if (oteloTime.TotalMinutes > 10 && temp.OteloBlockTime != DateTime.MinValue)
                            {
                                temp.LoginCounterOtelo = 0;
                                temp.OteloBlockTime = DateTime.MinValue;
                            }

                            temp.LoginCounterOtelo += 1;
                            updateDefinition = Builders<CustomerLoginEntity>.Update
                                .Set(c => c.LoginCounterOtelo, temp.LoginCounterOtelo)
                                .Set(c => c.OteloBlockTime, temp.OteloBlockTime);
                        }

                        await this.mongoService.SaveExistingEntity<CustomerLoginEntity>(this.mongoConnectionString, updateDefinition, typeof(CustomerLoginEntity).Name, temp.Id);
                    }
                    return this.Ok();
                }
            }
        }
        */
    }
