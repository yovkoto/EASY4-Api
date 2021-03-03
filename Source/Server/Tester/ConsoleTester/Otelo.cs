namespace ConsoleTester
{
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using Light.Easy.Web.Otelo.Domain;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;
    using System;
    using System.Collections.Generic;


    public class OteloTester : TesterBase
    {
        public OteloTester() : base("otelo") { }

        public override void Run() {
            OteloBrandService brandOtelo = new OteloBrandService(new BrandApiService(null), new StoreWebService(), default);

            var user = EasyPrincipal.ForDemo();

            /*
            var portfolio = brandOtelo.GetPortfolio(principal);
            
            var customer = brandOtelo.GetCustomer(principal, new Light.Easy.Brand.Domain.CustomerLogin() { 
                username = "491723120289",
                password = "wxo12345",
                type = Light.Easy.Domain.Common.Enums.ECustomerLoginType.password
            });
            */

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
                                    id = "HW-I-V-SUB0-1"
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

            OperationContext context = new OperationContext()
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

            context.model = new Document()
            {
                orderType = EOrderType.preactive,
                processId = resAct.data.processId,
                msisdn = order.msisdn
            };

            var resDoc = brandOtelo.Document(context);
            System.IO.File.WriteAllBytes(@"f:\otelo.cs." + resAct.data.processId + ".pdf", Convert.FromBase64String(resDoc.data.document));

            context.model = new OrderConfirm()
            {
                orderType = EOrderType.preactive,
                processId = resAct.data.processId,
                msisdn = order.msisdn,

                contractSummaryConfirmed = true,
                consent = new Light.Easy.Web.Otelo.Domain.Model.Consent.Consent() { 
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
