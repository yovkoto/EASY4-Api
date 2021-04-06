namespace ConsoleTester
{
    using DemoData;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using System.Linq;
    using Light.Easy.Models.DTO.Booking;

    public class OteloTester : TesterBase
    {
        OteloBrandService brandOtelo;

        public OteloTester() : base("otelo")
        {
            this.brandOtelo = new OteloBrandService(new BrandApiService(null), new StoreWebService(), cache, this.bookingService);
        }

        public override async Task Run() {
            //await this.RunBelated();
            //await this.RunTariffChange();
            //await this.RunTariffOption();
            //this.RunEC();
            //this.RunBNT();
            await this.RunLogin(DemoData.DemoOrder.OteloLoginPrepaid);
        }

        public async Task RunCancelation() {
        
        }

        public async Task RunBelated() {
            OperationContext context = new OperationContext()
            {
                id = Guid.NewGuid(),
                principal = user,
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

            var o = DemoData.DemoOrder.OteloOrderBelated;
            o.mnp = DemoData.DemoOrder.BelatedMnp;

            context.model = o;

            ((OrderDTO)context.model).customer = DemoData.DemoOrder.CustomerExisting;

            ((OrderDTO)context.model).config = new Light.Easy.Domain.Data.DTO.OrderConfigDTO()
            {
                msisdn = DemoOrder.ContractExistingPostpaid.msisdn
            };

            var resAct = brandOtelo.ActivationIntiate(context);

            context.model = new Light.Easy.Web.Otelo.Domain.Model.Document.Document()
            {
                orderType = EOrderType.belatedMnp, //EOrderType.preactive,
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
                orderType = EOrderType.mnp, //EOrderType.preactive,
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
        }

        public async Task RunTariffChange()
        {
            OperationContext context = new OperationContext()
            {
                id = Guid.NewGuid(),
                principal = user,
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

            context.model = DemoData.DemoOrder.OteloOrderTariffChange;

            ((OrderDTO)context.model).customer = DemoData.DemoOrder.CustomerExisting;

            ((OrderDTO)context.model).config = new Light.Easy.Domain.Data.DTO.OrderConfigDTO()
            {
                msisdn = DemoOrder.ContractExistingPostpaid.msisdn
            };

            var resAct = brandOtelo.ActivationIntiate(context);

            context.model = new Light.Easy.Web.Otelo.Domain.Model.Document.Document()
            {
                orderType = EOrderType.updateContract, //EOrderType.preactive,
                processId = resAct.data.processId,
                login = new CustomerLogin()
                {
                    username = DemoOrder.ContractExistingPostpaid.msisdn
                }
            };

            var resDoc = brandOtelo.Document(context);
            System.IO.File.WriteAllBytes(@"f:\otelo.cs." + resAct.data.processId + ".pdf", Convert.FromBase64String(resDoc.data.document));

            context.model = new OrderConfirm()
            {
                orderType = EOrderType.updateContract, //EOrderType.preactive,
                processId = resAct.data.processId,
                msisdn = DemoOrder.ContractExistingPostpaid.msisdn,

                contractSummaryConfirmed = true,
                consent = new Light.Easy.Web.Otelo.Domain.Model.Consent.OrderingConsent()
                {
                    adConsent = true,
                    passData = true,
                    contractTermsAccepted = true
                }
            };

            var resConf = brandOtelo.ActivationConfirm(context);
        }

        public async Task RunTariffOption()
        {
            OperationContext context = new OperationContext()
            {
                id = Guid.NewGuid(),
                principal = user,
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

            context.model = DemoData.DemoOrder.OteloOrderTariffOptions;

            ((OrderDTO)context.model).customer = DemoData.DemoOrder.CustomerExisting;

            ((OrderDTO)context.model).config = new Light.Easy.Domain.Data.DTO.OrderConfigDTO()
            {
                msisdn = DemoOrder.ContractExistingPostpaid.msisdn
            };

            var resAct = brandOtelo.ActivationIntiate(context);

            context.model = new Light.Easy.Web.Otelo.Domain.Model.Document.Document()
            {
                orderType = EOrderType.updateContract, //EOrderType.preactive,
                processId = resAct.data.processId,
                login = new CustomerLogin()
                {
                    username = DemoOrder.ContractExistingPostpaid.msisdn
                }
            };

            var resDoc = brandOtelo.Document(context);
            System.IO.File.WriteAllBytes(@"f:\otelo.cs." + resAct.data.processId + ".pdf", Convert.FromBase64String(resDoc.data.document));

            context.model = new OrderConfirm()
            {
                orderType = EOrderType.service, //EOrderType.preactive,
                processId = resAct.data.processId,
                msisdn = DemoOrder.ContractExistingPostpaid.msisdn,

                contractSummaryConfirmed = true,
                consent = new Light.Easy.Web.Otelo.Domain.Model.Consent.OrderingConsent()
                {
                    adConsent = true,
                    passData = true,
                    contractTermsAccepted = true
                }
            };

            var resConf = brandOtelo.ActivationConfirm(context);
        }

        public async Task RunBNT()
        {
            OperationContext context = new OperationContext()
            {
                id = Guid.NewGuid(),
                principal = user,
                model = DemoOrder.OteloLoginPostpaid1,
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
                orderType = EOrderType.mnp, //EOrderType.preactive,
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
                orderType = EOrderType.mnp, //EOrderType.preactive,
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

        public async Task RunLogin(CustomerLogin login) {
            OperationContext context = new OperationContext()
            {
                id = Guid.NewGuid(),
                principal = user,
                model = login,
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
        }

        public void RunECFromData()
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
            apiCalls.Add("promotions", System.IO.File.ReadAllText(dir + "\\data\\otelo\\ec.puc.promotions.json"));
            apiCalls.Add("payment", System.IO.File.ReadAllText(dir + "\\data\\otelo\\ec.puc.payment.json"));

            brandOtelo.Test(apiCalls);
        }
    }
}
