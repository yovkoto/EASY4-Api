namespace ConsoleTester
{
    using DemoData;
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using Light.Easy.Web.Otelo.Domain;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;
    using Light.Easy.Web.Otelo.Domain.Model.Document;
    using Microsoft.Extensions.Caching.StackExchangeRedis;
    using StackExchange.Redis;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public class OteloTester : TesterBase
    {
        public OteloTester() : base("otelo") { }

        public override async Task Run() {
            var cache = new Cache(new RedisCache(new RedisCacheOptions()
                    {
                        ConfigurationOptions = new ConfigurationOptions()
                        {
                            AbortOnConnectFail = false,
                            SyncTimeout = 3000,
                            EndPoints = { { ContainerContext.Current.Configuration.Global.Cache.Connection.Url } }
                        }
                    }
            ));

            OteloBrandService brandOtelo = new OteloBrandService(new BrandApiService(null), new StoreWebService(), cache, this.bookingService);

            var user = EasyPrincipal.ForDemo();

            /*
            var portfolio = brandOtelo.GetPortfolio(principal); 
            */

            OperationContext context = new OperationContext()
            {
                id = Guid.NewGuid(),
                principal = user,
                model = DemoOrder.OteloLogin, 
                data = new OperationData()
                {
                    clientIp = "83.169.48.67",
                    userAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/88.0.4324.190 Safari/537.36"
                },
                reaction = new OperationReaction()
                {
                    type = EOperationResponse.Bus
                }
            };

            var customer = await brandOtelo.GetCustomerAsync(context);

            context.model = new Light.Easy.Web.Otelo.Domain.Model.Validation.Address() { 
                address = new Light.Easy.Web.Otelo.Domain.Model.Base.Address() { 
                    street = "Schillstr.", houseNumber = "3", zip = "66113", city = "Saarbruken"
                },
                market = Light.Easy.Domain.Common.Enums.EMarket.PUC,
                retailerId = "99999999",
                type = Light.Easy.Web.Otelo.Domain.Model.Validation.EPersonTypeValidation.DELIVERY
            };
            var addr = brandOtelo.ValidateAddress(context);

            context = new OperationContext()
            {
                id = Guid.NewGuid(),
                principal = user,
                model = DemoData.DemoOrder.OteloBntProcess.orders[0], //actCheck, //order,
                data = new OperationData()
                {
                    clientIp = "83.169.48.67",
                    userAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/88.0.4324.190 Safari/537.36"
                },
                reaction = new OperationReaction() { 
                    type = EOperationResponse.Bus
                }
            };

            var resAct = brandOtelo.ActivationIntiate(context);

            context.model = new Light.Easy.Web.Otelo.Domain.Model.Document.Document()
            {
                orderType = EOrderType.preactive,
                processId = resAct.data.processId,
                login = new CustomerLogin() { 
                    username = DemoOrder.OteloBntProcess.orders[0].config.msisdn
                }
            };

            var resDoc = brandOtelo.Document(context);
            System.IO.File.WriteAllBytes(@"f:\otelo.cs." + resAct.data.processId + ".pdf", Convert.FromBase64String(resDoc.data.document));

            context.model = new OrderConfirm()
            {
                orderType = EOrderType.preactive,
                processId = resAct.data.processId,
                msisdn = DemoOrder.OteloBntProcess.orders[0].config.msisdn,

                contractSummaryConfirmed = true,
                consent = new Light.Easy.Web.Otelo.Domain.Model.Consent.OrderingConsent() { 
                    adConsent = true,
                    passData = true,
                    contractTermsAccepted = true
                }
            };

            var resConf = brandOtelo.ActivationConfirm(context);

            //brandOtelo.ActivationCheck(context);
            //brandOtelo.Order(context);
        }
    }
}
