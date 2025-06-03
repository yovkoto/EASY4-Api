namespace ConsoleTester
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using AutoMapper;
    using DemoData.OLD;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;
    using Light.Easy.Web.Support.Abstractions;
    using MassTransit;
    using Microsoft.Extensions.Logging;

    public class OteloTester : TesterBase
    {
        private readonly IBookingService bookingService;
        private readonly OteloBrandService brandOtelo;
        private readonly IBus bus;
        private readonly ITrnManagerServiceClient trnManagerService;

        public OteloTester(IBus bus, IMapper mapper, IBookingService bookingService, ICache cache, ITrnManagerServiceClient trnManagerService, ILogger<OteloBrandService> logger)
            : base("otelo", mapper)
        {
            this.bookingService = bookingService;
            this.bus = bus;
            this.trnManagerService = trnManagerService;
            this.brandOtelo = new OteloBrandService(new BrandApiService(null, null), new StoreWebService(), cache, this.bookingService, bus, null, null, this.trnManagerService, logger);
        }

        public override async Task Run()
        {
            await Task.CompletedTask;

            // this.Mass();
            // await this.RunValidate();
            // await this.RunTest();
            // await this.RunMapper();
            // await this.RunBelated();
            // await this.RunTariffChange();
            // await this.RunCancelation();
            // await this.RunTariffOption();
            // this.RunEC();
            // await this.RunBNT();
            // await this.RunLogin(DemoData.DemoOrder.OteloLoginPrepaid);
        }

        // private void Mass()
        // {
        //    try
        //    {
        //        string s = "{\"changed\":\"2021-04-30T09:16:10.985Z\",\"started\":\"2021-04-30T09:16:10.985Z\",\"ended\":\"2021-04-30T09:16:10.985Z\",\"parentId\":\"3fa85f64-5717-4562-b3fc-2c963f66afa6\",\"container\":\"string\",\"username\":\"string\",\"request\":\"string\",\"response\":\"string\",\"requestHeaders\":\"string\",\"responseHeaders\":\"string\",\"httpCode\":0,\"method\":\"string\",\"detailCode\":\"string\",\"url\":\"string\"}";

        // string cnn = "Endpoint=sb://easy4-test.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=9jyhQ+E5NjHDtvRCq9/w/49j1velWs+hb4armb4gKO4=";

        // string que = "light.easy.web.log.messaging.logwebrequestconsumer";

        // this.bus.Send(s);
        //        this.bus.Publish(s, new );
        //    }
        //    catch (Exception e)
        //    {

        // }
        // }
        public async Task RunValidate()
        {
            OperationContext context = new OperationContext()
            {
                Id = Guid.NewGuid(),
                Principal = this.user,

                // Model = DemoData.DemoOrder.Add, //bnt, bntPort, postpaidBnt,
                Data = new OperationData()
                {
                    ClientIp = "83.169.48.67",
                    UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/88.0.4324.190 Safari/537.36"
                },
                Reaction = new OperationReaction()
                {
                    Type = EOperationResponse.Bus
                }
            };

            context.Model = new Light.Easy.Web.Otelo.Domain.Model.Validation.Address()
            {
                AddressModel = new Light.Easy.Web.Otelo.Domain.Model.Base.Address()
                {
                    Street = "Vogelsanger Str.",
                    Zip = "50823",
                    City = "Köln",
                    Nr = "126"
                },
                Firstname = "Stefan",
                Surname = "Michev",
                TariffIdentifier = 5,
                Type = Light.Easy.Web.Otelo.Domain.Model.Validation.EPersonTypeValidation.DELIVERY,
                Gender = Light.Easy.Web.Otelo.Domain.Model.Customer.EGender.MALE,
                RetailerId = "99999999",
                Market = Light.Easy.Domain.Common.Enums.EMarket.PUC
            };

            var p = await this.brandOtelo.ValidateAddressAsync(context);
        }

        public async Task RunTest()
        {
            OperationContext context = new OperationContext()
            {
                Id = Guid.NewGuid(),
                Principal = this.user,
                Model = DemoOrder.OteloBntProcess, // bnt, bntPort, postpaidBnt,
                Data = new OperationData()
                {
                    ClientIp = "83.169.48.67",
                    UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/88.0.4324.190 Safari/537.36"
                },
                Reaction = new OperationReaction()
                {
                    Type = EOperationResponse.Bus
                }
            };

            (context.Model as ProcessDTO).Orders[0].Id = Guid.NewGuid();

            var p = await this.brandOtelo.Test(context);

            // var o = await this.bookingService.AddDocumentToOrderAsync(new AddDocumentToOrder()
            // {
            //    orderId = Guid.Parse("D9120051-3154-80B2-FDC0-4CE36D4F6C39"),
            //    username = "smm",
            //    document = new Document()
            //    {
            //        name = "test.pdf"
            //    }
            // });
        }

        public async Task RunMapper()
        {
            OperationContext context = new OperationContext()
            {
                Id = Guid.NewGuid(),
                Principal = this.user,
                Model = DemoOrder.OteloBntProcess, // bnt, bntPort, postpaidBnt,
                Data = new OperationData()
                {
                    ClientIp = "83.169.48.67",
                    UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/88.0.4324.190 Safari/537.36"
                },
                Reaction = new OperationReaction()
                {
                    Type = EOperationResponse.Bus
                }
            };

            (context.Model as ProcessDTO).Orders[0].Id = Guid.NewGuid();

            var p = await this.brandOtelo.Test(context);

            (context.Model as ProcessDTO).Customer.Firstname = "stevo";

            p = await this.brandOtelo.Test(context);

            (context.Model as ProcessDTO).Orders[0].Selection.Children[0].Children[0].Children.Add(new Tree("1111"));

            p = await this.brandOtelo.Test(context);
        }

        public async Task RunCancelation()
        {
            OperationContext context = new OperationContext()
            {
                Id = Guid.Parse("372DD82A-9A66-45FA-B276-BD9F9951309E"),
                Principal = this.user,
                Data = new OperationData()
                {
                    ClientIp = "83.169.48.67",
                    UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/88.0.4324.190 Safari/537.36"
                },
                Reaction = new OperationReaction()
                {
                    Type = EOperationResponse.Bus
                }
            };

            context.Model = new ContractDismissalDTO()
            {
                // @void = user.VoId,
                ContractId = "2721028",
                Reason = "WZA",
                Comment = "Test cancellation",
                DismissalDate = "2021-04-08"
            };

            var resc1 = this.brandOtelo.CancellationBnt(context);

            context.Model = new ContractTerminateDTO()
            {
                VoId = "10001020", // user.VoId,
                Reason = "WZA",
                Comment = "Cancellation TW/VVL"
            };

            var resc2 = this.brandOtelo.CancellationVvlTw(context);

            await Task.CompletedTask;
        }

        public async Task RunBelated()
        {
            OperationContext context = new OperationContext()
            {
                Id = Guid.NewGuid(),
                Principal = this.user,
                Data = new OperationData()
                {
                    ClientIp = "83.169.48.67",
                    UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/88.0.4324.190 Safari/537.36"
                },
                Reaction = new OperationReaction()
                {
                    Type = EOperationResponse.Bus
                }
            };

            var o = DemoOrder.OteloOrderBelated;

            // o.Config = DemoData.DemoOrder.BelatedMnp;
            context.Model = o;

            ((OrderDTO)context.Model).Customer = DemoOrder.CustomerExisting;

            ((OrderDTO)context.Model).Config = new List<OrderConfigDTO>()
            {
                new OrderConfigDTO()
            {
                Msisdn = DemoOrder.ContractExistingPostpaid.Msisdn
            }
            };

            var resAct = this.brandOtelo.ActivationIntiate(context);

            context.Model = new Light.Easy.Web.Otelo.Domain.Model.Document.Document()
            {
                orderType = EOrderType.belatedMnp, // EOrderType.preactive,
                processId = resAct.Data.ProcessId,
                login = new CustomerLogin()
                {
                    Username = DemoOrder.OteloBntProcess.Orders[0].Config[0].Msisdn
                }
            };

            var resDoc = this.brandOtelo.Document(context);
            System.IO.File.WriteAllBytes(@"f:\otelo.cs." + resAct.Data.ProcessId + ".pdf", Convert.FromBase64String(resDoc.Data.Content));

            context.Model = new OrderConfirm()
            {
                ActivationType = Light.Easy.Domain.Common.Enums.EActivationType.portDefault, // EOrderType.preactive,
                ProcessId = resAct.Data.ProcessId,
                Msisdn = DemoOrder.OteloBntProcess.Orders[0].Config[0].Msisdn,

                ContractSummaryConfirmed = false,
                Consent = new Light.Easy.Web.Otelo.Domain.Model.Consent.OrderingConsent()
                {
                    Advertising = true,
                    PassData = true,
                    ContractTermsAccepted = true
                }
            };

            var resConf = this.brandOtelo.ActivationConfirm(context);

            await Task.CompletedTask;
        }

        public async Task RunTariffChange()
        {
            OperationContext context = new OperationContext()
            {
                Id = Guid.NewGuid(),
                Principal = this.user,
                Data = new OperationData()
                {
                    ClientIp = "83.169.48.67",
                    UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/88.0.4324.190 Safari/537.36"
                },
                Reaction = new OperationReaction()
                {
                    Type = EOperationResponse.Bus
                }
            };

            context.Model = DemoOrder.OteloOrderTariffChange;

            ((OrderDTO)context.Model).Customer = DemoOrder.CustomerExisting;

            ((OrderDTO)context.Model).Config = new List<OrderConfigDTO>()
            {
                new OrderConfigDTO()
            {
                Msisdn = DemoOrder.ContractExistingPostpaidVVL.Msisdn
            }
            };

            var resAct = this.brandOtelo.ActivationIntiate(context);

            context.Model = new Light.Easy.Web.Otelo.Domain.Model.Document.Document()
            {
                orderType = EOrderType.updateContract, // EOrderType.preactive,
                processId = resAct.Data.ProcessId,
                login = new CustomerLogin()
                {
                    Username = DemoOrder.ContractExistingPostpaidVVL.Msisdn
                }
            };

            var resDoc = this.brandOtelo.Document(context);
            System.IO.File.WriteAllBytes(@"f:\otelo.cs." + resAct.Data.ProcessId + ".pdf", Convert.FromBase64String(resDoc.Data.Content));

            context.Model = new OrderConfirm()
            {
                ActivationType = Light.Easy.Domain.Common.Enums.EActivationType.updateContract, // EOrderType.preactive,
                ProcessId = resAct.Data.ProcessId,
                Msisdn = DemoOrder.ContractExistingPostpaidVVL.Msisdn,

                ContractSummaryConfirmed = false
            };

            var resConf = this.brandOtelo.ActivationConfirm(context);

            await Task.CompletedTask;
        }

        public async Task RunTariffOption()
        {
            OperationContext context = new OperationContext()
            {
                Id = Guid.NewGuid(),
                Principal = this.user,
                Data = new OperationData()
                {
                    ClientIp = "83.169.48.67",
                    UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/88.0.4324.190 Safari/537.36"
                },
                Reaction = new OperationReaction()
                {
                    Type = EOperationResponse.Bus
                }
            };

            context.Model = DemoOrder.OteloOrderTariffOptions;

            ((OrderDTO)context.Model).Customer = DemoOrder.CustomerExisting;

            ((OrderDTO)context.Model).Config = new List<OrderConfigDTO>()
            {
                new OrderConfigDTO()
            {
                Msisdn = DemoOrder.OteloLoginPostpaidVVL.Username
            }
            };

            var resAct = this.brandOtelo.ActivationIntiate(context);

            context.Model = new Light.Easy.Web.Otelo.Domain.Model.Document.Document()
            {
                orderType = EOrderType.service, // EOrderType.updateContract, //EOrderType.preactive,
                processId = resAct.Data.ProcessId,
                login = new CustomerLogin()
                {
                    Username = DemoOrder.OteloLoginPostpaidVVL.Username
                }
            };

            var resDoc = this.brandOtelo.Document(context);
            System.IO.File.WriteAllBytes(@"f:\otelo.cs." + resAct.Data.ProcessId + ".pdf", Convert.FromBase64String(resDoc.Data.Content));

            context.Model = new OrderConfirm()
            {
                ActivationType = Light.Easy.Domain.Common.Enums.EActivationType.bookService, // EOrderType.service, //EOrderType.preactive,
                ProcessId = resAct.Data.ProcessId,
                Msisdn = DemoOrder.OteloLoginPostpaidVVL.Username,

                ContractSummaryConfirmed = false,
                Consent = new Light.Easy.Web.Otelo.Domain.Model.Consent.OrderingConsent()
                {
                    Advertising = true,
                    PassData = true,
                    ContractTermsAccepted = true
                }
            };

            var resConf = this.brandOtelo.ActivationConfirm(context);

            await Task.CompletedTask;
        }

        public async Task RunBNT()
        {
            OperationContext context = new OperationContext()
            {
                Id = Guid.NewGuid(),
                Principal = this.user,
                Data = new OperationData()
                {
                    ClientIp = "83.169.48.67",
                    UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/88.0.4324.190 Safari/537.36"
                },
                Reaction = new OperationReaction()
                {
                    Type = EOperationResponse.Bus
                }
            };

            context = new OperationContext()
            {
                Id = Guid.NewGuid(),
                Principal = this.user,
                Model = DemoOrder.OteloBntProcess, // bnt, bntPort, postpaidBnt,
                Data = new OperationData()
                {
                    ClientIp = "83.169.48.67",
                    UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/88.0.4324.190 Safari/537.36"
                },
                Reaction = new OperationReaction()
                {
                    Type = EOperationResponse.Bus
                }
            };

            var p = await this.brandOtelo.Sync(context);

            context.Model = p.Orders[0];

            var resAct = await this.brandOtelo.InitiateAsync(context);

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
                Id = Guid.NewGuid(),
                Principal = this.user,
                Model = login,
                Data = new OperationData()
                {
                    ClientIp = "83.169.48.67",
                    UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/88.0.4324.190 Safari/537.36"
                },
                Reaction = new OperationReaction()
                {
                    Type = EOperationResponse.Bus
                }
            };

            var customer = await this.brandOtelo.GetCustomerAsync(context);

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

            await this.brandOtelo.Test(apiCalls);
        }
    }
}
