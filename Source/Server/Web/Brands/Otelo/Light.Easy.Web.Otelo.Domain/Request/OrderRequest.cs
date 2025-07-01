namespace Light.Easy.Web.Otelo.Domain.Request
{
    using System;
    using System.Linq;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Otelo.Domain.Model.Billing;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;
    using static Light.Easy.Domain.Common.Constants;

    public class OrderRequest : OteloBaseRequest
    {
        private BrandDTO epmPortfolio;
        private CustomerDTO customer;

        public OrderRequest(
            OperationContext operation,
            BrandDTO epmPortfolio,
            CustomerDTO customer)
            : base(operation)
        {
            this.epmPortfolio = epmPortfolio;
            this.customer = customer;

            this.Url = $"/product-order/initiate?channel={OteloBaseRequest.Channel}"; // &retailerId={operation.principal.VoId}";
            this.Method = System.Net.Http.HttpMethod.Post;

            this.Model = this.PrepareModel();
        }

        private Order PrepareModel()
        {
            OrderDTO data = this.Operation.Model as OrderDTO;

            EMarket market = EMarket.PUC;

            if (data.ActivationType == Easy.Domain.Common.Enums.EActivationType.actDefault
                || data.ActivationType == Easy.Domain.Common.Enums.EActivationType.portDefault)
            {
                market = this.GetMarket(data.Selection.Children[0].Id);
            }
            else
            {
                market = this.customer.Market;
            }

            // 2021-11-08 sm default EVN is NO
            if (data.Customer.Evn.EvnType == EEvnType.undefined)
            {
                data.Customer.Evn.EvnType = EEvnType.noEvn;
            }

            var order = new Order()
            {
                Customer = new Model.Customer.Customer()
                {
                    Gender = data.Customer.Salutation == ESalutation.male ? Domain.Model.Customer.EGender.MALE : Domain.Model.Customer.EGender.FEMALE,
                    Firstname = data.Customer.Firstname,
                    Surname = data.Customer.Surname,
                    BirthDate = data.Customer.Birthday.Value.ToString(Defaults.DefaultDateFormatIso),
                    Email = data.Customer.Email,
                    Password = data.Customer.Password,
                    Address = new Model.Base.Address()
                    {
                        Nr = data.Customer.Address.Nr + (!string.IsNullOrEmpty(data.Customer.Address.Nre) ? (" " + data.Customer.Address.Nre) : string.Empty),
                        Street = data.Customer.Address.Street,
                        Zip = data.Customer.Address.Zip,
                        City = data.Customer.Address.City

                        // Supplement = string.IsNullOrEmpty(data.Customer.Address.Nre) ? null : data.Customer.Address.Nre
                    }
                },
                Payment = new Model.Base.Payment()
                {
                    Type = data.Customer.Payment.Type == Easy.Domain.Common.Enums.EPaymentType.bank ? Domain.Model.Base.EOteloPaymentType.BankAccount : Domain.Model.Base.EOteloPaymentType.PrePayment,
                    Iban = data.Customer.Payment.Iban,
                    Owner = data.Customer.Payment.Owner
                },
                Identification = new Model.Customer.Identification()
                {
                    Authority = data.Customer.Identification.Authority,
                    Medium = Domain.Model.Customer.EIdCardMedium.IDC,
                    Number = data.Customer.Identification.Number,
                    Nationality = data.Customer.Identification.Nationality
                },
                Consent = new Model.Consent.OrderingConsent()
                {
                    // https://lightds.atlassian.net/browse/LDEV-1025
                    Advertising = data.Customer.Consent.ShareData,
                    ContractTermsAccepted = true,
                    PassData = data.Customer.Consent.Advertising
                },
                OrderContext = new ProductOrderContext()
                {
                    CustomerIp = this.Operation.Data.ClientIp,
                    UserAgent = this.Operation.Data.UserAgent,
                    RetailerId = this.Operation.Principal.VoId,
                    Market = market,
                    InceptionDate = data.ActivationDate.Date == DateTime.Today ? null : data.ActivationDate.ToString("yyyy-MM-dd")
                },
                Bill = new Model.Billing.Bill()
                {
                    Type = (EBillType)(int)data.Customer.Evn.EvnType,
                    SubscriptionType = EBillSubscriptionType.MONTHLY
                }
            };

            if (data.ActivationType == Easy.Domain.Common.Enums.EActivationType.portDefault
                || data.ActivationType == Easy.Domain.Common.Enums.EActivationType.belatedPorting)
            {
                var cfg = data.Config.First();
                order.Mnp = new Model.Mnp.Portation()
                {
                    PortingDateType = (EPortingDateType)(int)data.PortingType,
                    Msisdn = MsisdnHelper.ToGermanMsisdn(cfg.Msisdn),
                    Network = cfg.Network,
                    Provider = cfg.Provider,
                    PortingConsent = cfg.PortingConsent ?? false,
                    Firstname = data.ActivationType == Easy.Domain.Common.Enums.EActivationType.belatedPorting ? data.MnpCustomer.Firstname : (cfg.Customer != null && cfg.Customer.Firstname != null ? cfg.Customer.Firstname : data.Customer.Firstname),
                    Surname = data.ActivationType == Easy.Domain.Common.Enums.EActivationType.belatedPorting ? data.MnpCustomer.Surname : (cfg.Customer != null && cfg.Customer.Surname != null ? cfg.Customer.Surname : data.Customer.Surname),
                    BirthDate =
                    data.ActivationType == Easy.Domain.Common.Enums.EActivationType.belatedPorting
                    ? data.MnpCustomer.Birthday.Value.ToString(Defaults.DefaultDateFormatIso)
                    : cfg.Customer != null && cfg.Customer.Birthday.HasValue ? cfg.Customer.Birthday.Value.ToString(Defaults.DefaultDateFormatIso) : data.Customer.Birthday.Value.ToString(Defaults.DefaultDateFormatIso)
                };

                if (data.ActivationType == Easy.Domain.Common.Enums.EActivationType.belatedPorting)
                {
                    /*
                        2021-11-19 sm for belatedPorting maybe the customer will wish a new number, if not remains the same
                     */
                    if (!string.IsNullOrEmpty(data.Config.First().PortingNumber))
                    {
                        order.Mnp.Msisdn = data.Config.First().PortingNumber;
                    }
                }

                if (data.DifferentCustomer == true)
                {
                    order.Mnp.Firstname = data.MnpCustomer.Firstname;
                    order.Mnp.Surname = data.MnpCustomer.Surname;
                    order.Mnp.BirthDate = data.MnpCustomer.Birthday.Value.ToString(Defaults.DefaultDateFormatIso);
                }

                if (data.ActivationType == Easy.Domain.Common.Enums.EActivationType.belatedPorting)
                {
                    order.ProductOrderContext = order.OrderContext.ShallowCopy();
                    order.OrderContext = null;
                    order.Payment = null;
                    order.Identification = null;
                    order.Bill = null;
                    order.Customer = null;
                    order.Consent = null;
                }
            }
            else if (data.ActivationType == Easy.Domain.Common.Enums.EActivationType.updateContract)
            {
                order.ProductOrderContext = order.OrderContext.ShallowCopy();
                order.OrderContext = null;
                order.Payment = null;
                order.Identification = null;
                order.Bill = null;
                order.Customer = null;
            }

            order.Product = new Model.Store.Product();

            if (data.ActivationType == Easy.Domain.Common.Enums.EActivationType.bookService
                || data.ActivationType == Easy.Domain.Common.Enums.EActivationType.removeService)
            {
                order.Payment = null;
                order.Identification = null;
                order.Bill = null;
                order.Customer = null;
                order.Consent = null;
            }
            else
            {
                // 2021-07-20 sm for PUc and PUA
                // 2021-07-29 sm but not for portation
                // 2021-10-02 sm not for vvl or tw
                // 2021-10-11 sm not for belatedPorting
                if (!data.IsUpdateContract() && data.ActivationType != EActivationType.portDefault
                    && data.ActivationType != EActivationType.belatedPorting)
                {
                    if (!data.Customer.Identification.ValidFrom.HasValue)
                    {
                        throw new EasyException(ErrorCodes.Container.Otelo.OteloInvalidIdentDate);
                    }

                    order.RetailerIdentification = new Model.Customer.Identification()
                    {
                        Authority = data.Customer.Identification.Authority,
                        Medium = (Domain.Model.Customer.EIdCardMedium)Enum.Parse(typeof(Domain.Model.Customer.EIdCardMedium), data.Customer.Identification.Medium),
                        Number = data.Customer.Identification.Number,
                        Nationality = data.Customer.Identification.Nationality,
                        ValidFrom = data.Customer.Identification.ValidFrom.Value.ToString(Defaults.DefaultDateFormatIso),
                        ValidTo = data.Customer.Identification.ValidTo.Value.ToString(Defaults.DefaultDateFormatIso),
                        IdentPerson = data.Customer.Identification.IdentPerson,

                        // Method = Domain.Model.Customer.EIdMethodType.store
                    };
                }

                if (market == EMarket.PUA)
                {
                    // 2021-11-02 sm magma shit again
                    // CustomFormater: {"middlewareResult":{"CurrentMethod":null,"Error":null,"result":null,"message":"{\r\n  \"type\": \"http://www.w3.org/Protocols/rfc2616/rfc2616-sec10.html\",\r\n  \"status\": 400,\r\n  \"title\": \"Bad Request\",\r\n  \"detail\": {\r\n    \"code\": \"1000\",\r\n    \"title\": \"Erroneous Request\",\r\n    \"text\": \"deferred_identification: Deferred identification has to be set for Market PUA\"\r\n  }\r\n}","html":null,"XToken":null,"StatusCode":0,"ErrorType":0,"Status":0},"Document":{"document":null,"transparency_document":null,"token":null,"mref":null,"pdf_link":null,"pdf":null,"Error":{"type":"http://www.w3.org/Protocols/rfc2616/rfc2616-sec10.html","title":"Bad Request","status":400,"detail":{"code":"1000","title":"Erroneous Request","text":"deferred_identification: Deferred identification has to be set for Market PUA","corrected_address":null},"ErrorCode":1000,"ESource":0,"validation_messages":null},"HasError":true},"Links":null,"apiUrl":null,"method":null,"Error":{"type":"http://www.w3.org/Protocols/rfc2616/rfc2616-sec10.html","title":"Bad Request","status":400,"detail":{"code":"1000","title":"Erroneous Request","text":"deferred_identification: Deferred identification has to be set for Market PUA","corrected_address":null},"ErrorCode":1000,"ESource":0,"validation_messages":null},"MiddlewareErrorCode":1000,"MiddlewareError":"Middleware: Erroneous Request (1000)","MiddlewareErrorWithDefault":"Middleware: Erroneous Request (1000)","Corrected":false}
                    // CustomFormater: { "middlewareResult":{ "CurrentMethod":null,"Error":null,"result":null,"message":"{\r\n  \"type\": \"http://www.w3.org/Protocols/rfc2616/rfc2616-sec10.html\",\r\n  \"status\": 400,\r\n  \"title\": \"Bad Request\",\r\n  \"detail\": {\r\n    \"code\": \"1000\",\r\n    \"title\": \"Erroneous Request\",\r\n    \"text\": \"identification: one  of identification, deferred_identification or retailer_identification must be provided, 2 given\"\r\n  }\r\n}","html":null,"XToken":null,"StatusCode":0,"ErrorType":0,"Status":0},"Document":{ "document":null,"transparency_document":null,"token":null,"mref":null,"pdf_link":null,"pdf":null,"Error":{ "type":"http://www.w3.org/Protocols/rfc2616/rfc2616-sec10.html","title":"Bad Request","status":400,"detail":{ "code":"1000","title":"Erroneous Request","text":"identification: one  of identification, deferred_identification or retailer_identification must be provided, 2 given","corrected_address":null},"ErrorCode":1000,"ESource":0,"validation_messages":null},"HasError":true},"Links":null,"apiUrl":null,"method":null,"Error":{ "type":"http://www.w3.org/Protocols/rfc2616/rfc2616-sec10.html","title":"Bad Request","status":400,"detail":{ "code":"1000","title":"Erroneous Request","text":"identification: one  of identification, deferred_identification or retailer_identification must be provided, 2 given","corrected_address":null},"ErrorCode":1000,"ESource":0,"validation_messages":null},"MiddlewareErrorCode":1000,"MiddlewareError":"Middleware: Erroneous Request (1000)","MiddlewareErrorWithDefault":"Middleware: Erroneous Request (1000)","Corrected":false}
                    if (data.ActivationType == EActivationType.portDefault)
                    {
                        order.Identification = null;
                    }

                    // 2024-12-19 sm: number added to this object because https://lightds.atlassian.net/browse/LDEV-1618
                    order.DeferredIdentification = new Model.Customer.Identification()
                    {
                        Nationality = data.Customer.Identification.Nationality,
                        Number = data.Customer.Identification.Number,
                        Method = Domain.Model.Customer.EIdMethodType.store,
                        Medium = (Domain.Model.Customer.EIdCardMedium)Enum.Parse(typeof(Domain.Model.Customer.EIdCardMedium), data.Customer.Identification.Medium)
                    };
                    order.RetailerIdentification = null; // we remove this because otelo does not like when we pass both of them (retailer_identif + deffered_ident)
                }
            }

            this.ApplySelection(data, order.Product, data.Selection);

            // v.g. 10.01.2022  --> https://lightds.atlassian.net/browse/EO-820
            if (data.ActivationType == Easy.Domain.Common.Enums.EActivationType.belatedPorting)
            {
                order.Product = null;
            }

            return order;
        }

        private void ApplySelection(
            OrderDTO order,
            Model.Store.Product target,
            Tree tree)
        {
            Tree options = null;

            // how it used to be v.g. 20231012
            // if (order.ActivationType == EActivationType.bookService
            //    || order.ActivationType == EActivationType.removeService)
            // {
            //    // directly
            //    options = tree;
            // }
            // else
            // {
            //    // product/hardware
            //    options = tree.Children[0].Children[0];

            // target.Id = int.Parse(tree.Children[0].Id);

            // if (tree.Children[0].Children[0].Id != HardwareClasses.SIMONLY)
            //    {
            //        target.HardwareInfo = new Model.Store.Hardware()
            //        {
            //            HardwareClassName = tree.Children[0].Children[0].Id,
            //            Imei = order.Config.First().Imei
            //        };
            //    }
            // }

            //------------
            // v.g. the upper part is how it used to be in otelo book service we were not saving the selected option upon sync process in db
            // if we dont comment the first book service if later here var epm = this.epmPortfolio.Options.Where(x => x.Id == o.Id) we will check by productid
            // product/hardware
            options = tree.Children[0].Children[0];

            target.Id = int.Parse(tree.Children[0].Id);

            if (tree.Children[0].Children[0].Id != HardwareClasses.SIMONLY)
            {
                target.HardwareInfo = new Model.Store.Hardware()
                {
                    HardwareClassName = tree.Children[0].Children[0].Id,
                    // 2025-06-30 sm: as bespoken with SP & FK => disabled
                    //Imei = order.Config.First().Imei
                };
            }

            target.PromoCode = order.PromoCode != null ? order.PromoCode : null;

            foreach (var o in options.Children)
            {
                var epm = this.epmPortfolio.Options.Where(x => x.Id == o.Id).FirstOrDefault();

                if (epm == null)
                {
                    throw new EasyException(ErrorCodes.Booking.OptionMissingEpm);
                }

                if (epm.Type == EServiceType.promotion || epm.Type == EServiceType.oteloVoucher)
                {
                    if (target.Promotions == null)
                    {
                        target.Promotions = new System.Collections.Generic.List<Model.Promotion>();
                    }

                    target.Promotions.Add(new Model.Promotion()
                    {
                        Id = int.Parse(o.Id)
                    });
                }
                else
                {
                    if (target.Options == null)
                    {
                        target.Options = new System.Collections.Generic.List<Model.Store.TariffOption>();
                    }

                    target.Options.Add(new Model.Store.TariffOption()
                    {
                        Id = o.Id
                    });
                }
            }
        }

        private EMarket GetMarket(string id)
        {
            var prod = this.epmPortfolio.Products
                .Where(x => x.Id == id)
                .First();

            if (prod.CreditDebitType == ECreditDebitType.undefined)
            {
                throw new EasyException(ErrorCodes.Container.Epm.InvalidCreditDebitType);
            }

            return prod.CreditDebitType == ECreditDebitType.postpaid ?
                    EMarket.PUC : EMarket.PUA;
        }
    }

    public class OrderInitiateRequest : OteloBaseRequest
    {
        public OrderInitiateRequest(OrderDTO order)
        {
            this.Url = $"/product-order/initiate";
            this.Method = System.Net.Http.HttpMethod.Post;
        }
    }

    public class OrderDocumentsRequest : OteloBaseRequest
    {
        public OrderDocumentsRequest(string processId)
        {
            this.Url = $"/product-order/{processId}/documents";
            this.Method = System.Net.Http.HttpMethod.Get;
        }
    }

    public class OrderConfirmRequest : OteloBaseRequest
    {
        public OrderConfirmRequest(string processId)
        {
            this.Url = $"/product-order/{processId}/documents";
            this.Method = System.Net.Http.HttpMethod.Get;
        }
    }
}
