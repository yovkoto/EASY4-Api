namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;
    using Light.Easy.Domain.Security;
    using System.Linq;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Otelo.Domain.Model.Billing;
    using Light.Easy.Domain.Shared.Error;
    using static Light.Easy.Domain.Common.Constants;
    using System;

    public class OrderRequest : OteloBaseRequest
    {
        BrandDTO epmPortfolio;
        CustomerDTO customer;

        public OrderRequest(OperationContext operation,
            BrandDTO epmPortfolio,
            CustomerDTO customer) : base(operation)
        {
            this.epmPortfolio = epmPortfolio;
            this.customer = customer;

            this.Url = $"/product-order/initiate?channel={OteloBaseRequest.Channel}";// &retailerId={operation.principal.VoId}";
            this.Method = System.Net.Http.HttpMethod.Post;

            this.Model = this.PrepareModel();
        }

        Order PrepareModel()
        {
            OrderDTO data = this.Operation.Model as OrderDTO;

            //todo: take the market from tariffid
            EMarket market = EMarket.PUC;

            if (data.ActivationType == Easy.Domain.Common.Enums.EActivationType.actDefault
                || data.ActivationType == Easy.Domain.Common.Enums.EActivationType.portDefault)
                market = this.GetMarket(data.Selection.Children[0].Id);
            else
                market = this.customer.Market;

            var order = new Order()
            {
                Customer = new Model.Customer.Customer()
                {
                    Firstname = data.Customer.Firstname,
                    Surname = data.Customer.Surname,
                    BirthDate = data.Customer.Birthday.Value.ToString(Defaults.DefaultDateFormatIso),
                    Email = data.Customer.Email,
                    Password = data.Customer.Password,
                    Address = new Model.Base.Address()
                    {
                        Nr = data.Customer.Address.Nr,
                        Street = data.Customer.Address.Street,
                        Zip = data.Customer.Address.Zip,
                        City = data.Customer.Address.City
                    }
                },
                Payment = new Model.Base.Payment()
                {
                    Type = data.Customer.Payment.type == Easy.Domain.Common.Enums.EPaymentType.bank ? Domain.Model.Base.EOteloPaymentType.BankAccount : Domain.Model.Base.EOteloPaymentType.PrePayment,
                    Iban = data.Customer.Payment.iban,
                    Owner = data.Customer.Payment.owner
                },
                Identification = new Model.Customer.Identification()
                {
                    Authority = data.Customer.Ident.Authority,
                    Medium = Domain.Model.Customer.EIdCardMedium.IDC,
                    Number = data.Customer.Ident.Number,
                    Nationality = data.Customer.Ident.Nationality
                },
                Consent = new Model.Consent.OrderingConsent()
                {
                    Advertising = data.Customer.Consent.Advertising,
                    ContractTermsAccepted = true, //data.customer.consent.contractTerms,
                    PassData = data.Customer.Consent.ShareData
                },
                OrderContext = new ProductOrderContext()
                {
                    CustomerIp = this.Operation.Data.ClientIp,
                    UserAgent = this.Operation.Data.UserAgent,
                    RetailerId = this.Operation.Principal.VoId,
                    Market = market
                },
                Bill = new Model.Billing.Bill()
                {
                    Type = (EBillType)((int)data.Customer.Evn.EvnType), // Domain.Model.Billing.EBillType.COMPLETE,
                    SubscriptionType = EBillSubscriptionType.MONTHLY
                }
            };

            if (data.ActivationType == Easy.Domain.Common.Enums.EActivationType.portDefault
                || data.ActivationType == Easy.Domain.Common.Enums.EActivationType.belatedPorting)
            {
                order.Mnp = new Model.Mnp.Portation()
                {
                    PortingDateType = data.Mnp.PortingDateType,
                    Msisdn = data.Config.Msisdn,
                    Network = data.Mnp.Network,
                    Provider = data.Mnp.Provider,
                    PortingConsent = data.Mnp.PortingConsent,
                    Firstname = data.Customer.Firstname,
                    Surname = data.Customer.Surname,
                    BirthDate = data.Customer.Birthday.Value.ToString(Defaults.DefaultDateFormatIso)
                };

                if (data.ActivationType == Easy.Domain.Common.Enums.EActivationType.belatedPorting)
                    order.Mnp.Msisdn = data.Mnp.PortingNumber;

                if (data.Mnp.DifferentCustomer)
                {
                    order.Mnp.Firstname = data.Mnp.Customer.Firstname;
                    order.Mnp.Surname = data.Mnp.Customer.Surname;
                    order.Mnp.BirthDate = data.Mnp.Customer.Birthday.Value.ToString(Defaults.DefaultDateFormatIso);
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
                    order.RetailerIdentification = new Model.Customer.Identification()
                    {
                        Authority = data.Customer.Ident.Authority,
                        Medium = (Domain.Model.Customer.EIdCardMedium)Enum.Parse(typeof(Domain.Model.Customer.EIdCardMedium), data.Customer.Ident.Medium),
                        Number = data.Customer.Ident.Number,
                        Nationality = data.Customer.Ident.Nationality,
                        ValidFrom = data.Customer.Ident.ValidFrom.Value.ToString(Defaults.DefaultDateFormatIso),
                        ValidTo = data.Customer.Ident.ValidTo.Value.ToString(Defaults.DefaultDateFormatIso),
                        IdentPerson = data.Customer.Ident.IdentPerson,
                        //Method = Domain.Model.Customer.EIdMethodType.store
                    };

                if (market == EMarket.PUA)
                {
                    order.DeferredIdentification = new Model.Customer.Identification()
                    {
                        Nationality = data.Customer.Ident.Nationality,
                        Method = Domain.Model.Customer.EIdMethodType.store,
                        Medium = (Domain.Model.Customer.EIdCardMedium)Enum.Parse(typeof(Domain.Model.Customer.EIdCardMedium), data.Customer.Ident.Medium)
                    };
                }
            }

            this.ApplySelection(data, order.Product, data.Selection);

            return order;
        }

        void ApplySelection(OrderDTO order,
            Model.Store.Product target,
            Tree tree)
        {

            Tree options = null;

            if (order.ActivationType == EActivationType.bookService
                || order.ActivationType == EActivationType.removeService)
            {
                // directly
                options = tree;
            }
            else
            {
                // product/hardware
                options = tree.Children[0].Children[0];

                target.Id = int.Parse(tree.Children[0].Id);

                if (tree.Children[0].Children[0].Id != HardwareClasses.SIMONLY)
                    target.HardwareInfo = new Model.Store.Hardware()
                    {
                        HardwareClassName = tree.Children[0].Children[0].Id,
                        Imei = order.Config.Imei
                    };
            }

            target.PromoCode = order.PromoCode != null ? order.PromoCode : null;

            foreach (var o in options.Children)
            {
                var epm = this.epmPortfolio.Options.Where(x => x.Id == o.Id).FirstOrDefault();

                if (epm == null)
                    throw new EasyException(ErrorCodes.Booking.OptionMissingEpm);

                if (epm.Type == EServiceType.promotion || epm.Type == EServiceType.oteloVoucher)
                {
                    if (target.Promotions == null)
                        target.Promotions = new System.Collections.Generic.List<Model.Promotion>();

                    target.Promotions.Add(new Model.Promotion()
                    {
                        Id = int.Parse(o.Id)
                    });
                }
                else
                {
                    if (target.Options == null)
                        target.Options = new System.Collections.Generic.List<Model.Store.TariffOption>();

                    target.Options.Add(new Model.Store.TariffOption()
                    {
                        Id = o.Id
                    });
                }
            }
        }

        EMarket GetMarket(string id)
        {
            var prod = this.epmPortfolio.Products
                .Where(x => x.Id == id)
                .First();

            if (prod.CreditDebitType == ECreditDebitType.undefined)
                throw new EasyException(ErrorCodes.Container.Epm.InvalidCreditDebitType);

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
