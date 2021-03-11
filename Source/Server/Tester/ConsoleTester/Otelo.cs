namespace ConsoleTester
{
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Security;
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
                        ConfigurationOptions= new ConfigurationOptions()
                        {
                            AbortOnConnectFail = false,
                            SyncTimeout = 3000,
                            EndPoints = { { ContainerContext.Current.Configuration.Global.Cache.Connection.Url } }
                        }
                    }
            ));

            OteloBrandService brandOtelo = new OteloBrandService(new BrandApiService(null), new StoreWebService(), cache);

            var user = EasyPrincipal.ForDemo();

            /*
            var portfolio = brandOtelo.GetPortfolio(principal); 
            */
            var login = new CustomerLogin()
            {
                username = "491740334045", //"491723120289",
                password = "wxo12345",
                type = Light.Easy.Domain.Common.Enums.ECustomerLoginType.password
            };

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
                responseConfiguration = new OperationResponse()
                {
                    type = EOperationResponse.Bus
                }
            };

            var customer = await brandOtelo.GetCustomer(context);


            context.model = new Light.Easy.Web.Otelo.Domain.Model.Validation.Address() { 
                address = new Light.Easy.Web.Otelo.Domain.Model.Base.Address() { 
                    street = "Schillstr.", houseNumber = "3", zip = "66113", city = "Saarbruken"
                },
                market = Light.Easy.Domain.Common.Enums.EMarket.PUC,
                retailerId = "99999999",
                type = Light.Easy.Web.Otelo.Domain.Model.Validation.EPersonTypeValidation.DELIVERY
            };
            brandOtelo.ValidateAddress(context);

            var consents = brandOtelo.Consents(context);

            var order = new OrderDTO() { 
                msisdn = "491620042008",
                activationCode = "1111",

                selection = new Light.Easy.Domain.Shared.Models.Tree() { 
                    id = "55", // "102838211", //"55",
                    children = new List<Light.Easy.Domain.Shared.Models.Tree>()
                    {
                        new Light.Easy.Domain.Shared.Models.Tree() { 
                            id = HardwareClasses.items[0].id,
                            children = new List<Light.Easy.Domain.Shared.Models.Tree>(){ 
                                new Light.Easy.Domain.Shared.Models.Tree() { 
                                    id = "HW-I-V-SUB0-1",
                                    children = new List<Light.Easy.Domain.Shared.Models.Tree>() { 
                                        new Light.Easy.Domain.Shared.Models.Tree() { 
                                            id = "998531"
                                        }
                                    }
                                }
                            }
                        }
                    }
                },
                customer = new CustomerDTO() { 
                    address = new Light.Easy.Domain.Shared.Models.Address() { 
                        street = "Vogelsanger Str.",
                        nr = "126",
                        zip = "50823",
                        city ="Köln"
                    },
                    birthday = new DateTime(1976,12,21),
                    password = "Wxo+12345",
                    email = "dummy@avarto.de",
                    firstname = "Jon",
                    surname = "Bovi",
                    consent = new Light.Easy.Domain.Shared.Models.Consent() { 
                        advertising = true,
                        contractTerms = true,
                        shareData = true
                    },
                    payment = new Light.Easy.Domain.Shared.Models.Payment() { 
                        type = Light.Easy.Domain.Common.Enums.EPaymentType.bank,
                        iban = "DE02700100800030876808",
                        owner = "Jon Bovi"
                    },
                    ident = new Light.Easy.Domain.Shared.Models.Identification() { 
                        authority = "Bonn",
                        number = "1234567891",
                        medium = "IDC",
                        nationality = "DEU"
                    }
                }
            };

            var actCheck = new ActivationCheck()
            {
                msisdn = "491620042008",
                code = "1111"
            };

            context = new OperationContext()
            {
                id = Guid.NewGuid(),
                principal = user,
                model = order, //actCheck, //order,
                data = new OperationData()
                {
                    clientIp = "83.169.48.67",
                    userAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/88.0.4324.190 Safari/537.36"
                },
                responseConfiguration = new OperationResponse() { 
                    type = EOperationResponse.Bus
                }
            };

            var resAct = brandOtelo.ActivationIntiate(context);

            context.model = new Light.Easy.Web.Otelo.Domain.Model.Document.Document()
            {
                orderType = EOrderType.preactive,
                processId = resAct.data.processId,
                login = new CustomerLogin() { 
                    username = order.msisdn
                }
            };

            var resDoc = brandOtelo.Document(context);
            System.IO.File.WriteAllBytes(@"f:\otelo.cs." + resAct.data.processId + ".pdf", Convert.FromBase64String(resDoc.data.document));

            context.model = new OrderConfirm()
            {
                orderType = EOrderType.preactive,
                processId = resAct.data.processId,
                msisdn = order.msisdn,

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
