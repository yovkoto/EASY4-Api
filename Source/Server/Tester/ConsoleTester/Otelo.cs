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
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Domain.Data.DTO;
    using MassTransit;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using AutoMapper;

    public class OteloTester : TesterBase
    {
        private readonly IBookingService bookingService;
        private readonly OteloBrandService brandOtelo;

        public OteloTester(IBus bus, IMapper mapper, IBookingService bookingService, ICache cache) : base("otelo", mapper)
        {
            this.bookingService = bookingService;
            this.brandOtelo = new OteloBrandService(new BrandApiService(null, null), new StoreWebService(), cache, this.bookingService, bus);
        }

        public override async Task Run()
        {
            await this.RunTest();
            //await this.RunMapper();
            //await this.RunBelated();
            //await this.RunTariffChange();
            //await this.RunCancelation();
            //await this.RunTariffOption();
            //this.RunEC();
            //await this.RunBNT();
            //await this.RunLogin(DemoData.DemoOrder.OteloLoginPrepaid);
        }

        public async Task RunTest()
        {
            OperationContext context = new OperationContext()
            {
                id = Guid.NewGuid(),
                principal = user,
                model = DemoData.DemoOrder.OteloBntProcess, //bnt, bntPort, postpaidBnt,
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

            (context.model as ProcessDTO).orders[0].id = Guid.NewGuid();

            var p = await brandOtelo.Test(context);
            //var o = await this.bookingService.AddDocumentToOrderAsync(new AddDocumentToOrder()
            //{
            //    orderId = Guid.Parse("D9120051-3154-80B2-FDC0-4CE36D4F6C39"),
            //    username = "smm",
            //    document = new Document()
            //    {
            //        name = "test.pdf"
            //    }
            //});
        }

        public async Task RunMapper()
        {
            OperationContext context = new OperationContext()
            {
                id = Guid.NewGuid(),
                principal = user,
                model = DemoData.DemoOrder.OteloBntProcess, //bnt, bntPort, postpaidBnt,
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

            (context.model as ProcessDTO).orders[0].id = Guid.NewGuid();

            var p = await brandOtelo.Test(context);

            (context.model as ProcessDTO).customer.firstname = "stevo";

            p = await brandOtelo.Test(context);

            (context.model as ProcessDTO).orders[0].selection.children[0].children[0].children.Add(new Tree("1111"));

            p = await brandOtelo.Test(context);
        }

        public async Task RunCancelation()
        {
            OperationContext context = new OperationContext()
            {
                id = Guid.Parse("372DD82A-9A66-45FA-B276-BD9F9951309E"),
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

            context.model = new ContractDismissalDTO()
            {
                //@void = user.VoId,
                contractId = "2721028",
                reason = "WZA",
                comment = "Test cancellation",
                dismissalDate = "2021-04-08"
            };

            var resc1 = brandOtelo.CancellationBnt(context);

            context.model = new ContractTerminateDTO()
            {
                @void = "10001020", //user.VoId,
                reason = "WZA",
                comment = "Cancellation TW/VVL"
            };

            var resc2 = brandOtelo.CancellationVvlTw(context);

            await Task.CompletedTask;
        }

        public async Task RunBelated()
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

            var o = DemoData.DemoOrder.OteloOrderBelated;
            o.mnp = DemoData.DemoOrder.BelatedMnp;

            context.model = o;

            ((OrderDTO)context.model).customer = DemoData.DemoOrder.CustomerExisting;

            ((OrderDTO)context.model).config = new OrderConfigDTO()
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
                activationType = Light.Easy.Domain.Common.Enums.EActivationType.portDefault, //EOrderType.preactive,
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

            await Task.CompletedTask;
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

            ((OrderDTO)context.model).config = new OrderConfigDTO()
            {
                msisdn = DemoOrder.ContractExistingPostpaidVVL.msisdn
            };

            var resAct = brandOtelo.ActivationIntiate(context);

            context.model = new Light.Easy.Web.Otelo.Domain.Model.Document.Document()
            {
                orderType = EOrderType.updateContract, //EOrderType.preactive,
                processId = resAct.data.processId,
                login = new CustomerLogin()
                {
                    username = DemoOrder.ContractExistingPostpaidVVL.msisdn
                }
            };

            var resDoc = brandOtelo.Document(context);
            System.IO.File.WriteAllBytes(@"f:\otelo.cs." + resAct.data.processId + ".pdf", Convert.FromBase64String(resDoc.data.document));

            context.model = new OrderConfirm()
            {
                activationType = Light.Easy.Domain.Common.Enums.EActivationType.updateContract, //EOrderType.preactive,
                processId = resAct.data.processId,
                msisdn = DemoOrder.ContractExistingPostpaidVVL.msisdn,

                contractSummaryConfirmed = true
            };

            var resConf = brandOtelo.ActivationConfirm(context);

            await Task.CompletedTask;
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

            ((OrderDTO)context.model).config = new OrderConfigDTO()
            {
                msisdn = DemoOrder.OteloLoginPostpaidVVL.username
            };

            var resAct = brandOtelo.ActivationIntiate(context);

            context.model = new Light.Easy.Web.Otelo.Domain.Model.Document.Document()
            {
                orderType = EOrderType.service, //EOrderType.updateContract, //EOrderType.preactive,
                processId = resAct.data.processId,
                login = new CustomerLogin()
                {
                    username = DemoOrder.OteloLoginPostpaidVVL.username
                }
            };

            var resDoc = brandOtelo.Document(context);
            System.IO.File.WriteAllBytes(@"f:\otelo.cs." + resAct.data.processId + ".pdf", Convert.FromBase64String(resDoc.data.document));

            context.model = new OrderConfirm()
            {
                activationType = Light.Easy.Domain.Common.Enums.EActivationType.bookService, // EOrderType.service, //EOrderType.preactive,
                processId = resAct.data.processId,
                msisdn = DemoOrder.OteloLoginPostpaidVVL.username,

                contractSummaryConfirmed = true,
                consent = new Light.Easy.Web.Otelo.Domain.Model.Consent.OrderingConsent()
                {
                    adConsent = true,
                    passData = true,
                    contractTermsAccepted = true
                }
            };

            var resConf = brandOtelo.ActivationConfirm(context);

            await Task.CompletedTask;
        }

        public async Task RunBNT()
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

            context = new OperationContext()
            {
                id = Guid.NewGuid(),
                principal = user,
                model = DemoData.DemoOrder.OteloBntProcess, //bnt, bntPort, postpaidBnt,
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

            var p = await brandOtelo.Sync(context);

            context.model = p.orders[0];

            var resAct = await brandOtelo.OrderAsync(context);

            /*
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
            */
        }

        public async Task RunLogin(CustomerLogin login)
        {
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

            await Task.CompletedTask;
        }

        public async Task RunECFromData()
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

            await brandOtelo.Test(apiCalls);
        }
    }
}
