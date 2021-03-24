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
    using System.Linq;
    using static System.Net.Mime.MediaTypeNames;

    public class OteloTester : TesterBase
    {
        OteloBrandService brandOtelo;

        public OteloTester() : base("otelo") 
        {
            this.brandOtelo = new OteloBrandService(new BrandApiService(null), new StoreWebService(), cache, this.bookingService);
        }

        public override async Task Run() {
            await this.RunD();
        }

        public async Task RunD()
        { 
            OperationContext context = new OperationContext()
            {
                id = Guid.NewGuid(),
                principal = user,
                model = DemoOrder.OteloLoginPostpaid,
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

            context.model = new Light.Easy.Web.Otelo.Domain.Model.Validation.Address()
            {
                address = Addresses.data.First().address,
                market = Light.Easy.Domain.Common.Enums.EMarket.PUC,
                retailerId = "99999999",
                type = Light.Easy.Web.Otelo.Domain.Model.Validation.EPersonTypeValidation.DELIVERY
            };
            var addr = brandOtelo.ValidateAddress(context);

            context = new OperationContext()
            {
                id = Guid.NewGuid(),
                principal = user,
                model = DemoData.DemoOrder.OteloBntProcess.orders[1], //actCheck, //order,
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

            var resAct = brandOtelo.ActivationIntiate(context);

            context.model = new Light.Easy.Web.Otelo.Domain.Model.Document.Document()
            {
                orderType = EOrderType.preactive,
                processId = resAct.data.processId,
                login = new CustomerLogin()
                {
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
                consent = new Light.Easy.Web.Otelo.Domain.Model.Consent.OrderingConsent()
                {
                    adConsent = true,
                    passData = true,
                    contractTermsAccepted = true
                }
            };

            var resConf = brandOtelo.ActivationConfirm(context);

            //brandOtelo.ActivationCheck(context);
            //brandOtelo.Order(context);
        }

        public async Task RunEC()
        {
            Dictionary<string, string> apiCalls = new Dictionary<string, string>();

            string dir = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);

            apiCalls.Add("customer", System.IO.File.ReadAllText(dir + "\\data\\otelo\\ec.puc.customer.json"));
            apiCalls.Add("booked", System.IO.File.ReadAllText(dir + "\\data\\otelo\\ec.puc.booked.json"));
            apiCalls.Add("bookable", System.IO.File.ReadAllText(dir + "\\data\\otelo\\ec.puc.bookable.json"));
            apiCalls.Add("consumption", System.IO.File.ReadAllText(dir + "\\data\\otelo\\ec.puc.consumption.json"));
            apiCalls.Add("documents", System.IO.File.ReadAllText(dir + "\\data\\otelo\\ec.puc.documents.json"));
            apiCalls.Add("consents", System.IO.File.ReadAllText(dir + "\\data\\otelo\\ec.puc.consents.json"));
            apiCalls.Add("gdpr", System.IO.File.ReadAllText(dir + "\\data\\otelo\\ec.puc.gdpr.json"));

            brandOtelo.Test(apiCalls);
        }
    }
}
