namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;
    using Light.Easy.Domain.Security;
    using System.Linq;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models.Selections;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Error;
    using static Light.Easy.Domain.Common.Constants;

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

            this.url = $"/product-order/initiate?channel={OteloBaseRequest.Channel}";// &retailerId={operation.principal.VoId}";
            this.method = System.Net.Http.HttpMethod.Post;

            this.model = this.PrepareModel();
        }

        Order PrepareModel()
        {
            OrderDTO data = this.operation.model as OrderDTO;

            //todo: take the market from tariffid
            EMarket market = EMarket.PUC;

            if (data.activationType == Easy.Domain.Common.Enums.EActivationType.actDefault
                || data.activationType == Easy.Domain.Common.Enums.EActivationType.portDefault)
                market = this.GetMarket(data.selection.children[0].id);
            else
                market = this.customer.market;

            var order = new Order()
            {
                customer = new Model.Customer.Customer()
                {
                    firstname = data.customer.firstname,
                    surname = data.customer.surname,
                    birthDate = data.customer.birthday.Value.ToString(Defaults.DefaultDateFormatIso),
                    email = data.customer.email,
                    password = data.customer.password,
                    address = new Model.Base.Address()
                    {
                        nr = data.customer.address.nr,
                        street = data.customer.address.street,
                        zip = data.customer.address.zip,
                        city = data.customer.address.city
                    }
                },
                payment = new Model.Base.Payment()
                {
                    type = data.customer.payment.type == Easy.Domain.Common.Enums.EPaymentType.bank ? Model.Base.EOteloPaymentType.BankAccount : Model.Base.EOteloPaymentType.PrePayment,
                    iban = data.customer.payment.iban,
                    owner = data.customer.payment.owner
                },
                identification = new Model.Customer.Identification()
                {
                    authority = data.customer.ident.authority,
                    medium = Model.Customer.EIdCardMedium.IDC,
                    number = data.customer.ident.number,
                    nationality = data.customer.ident.nationality
                },
                consent = new Model.Consent.OrderingConsent()
                {
                    adConsent = data.customer.consent.advertising,
                    contractTermsAccepted = true, //data.customer.consent.contractTerms,
                    passData = data.customer.consent.shareData
                },
                orderContext = new ProductOrderContext()
                {
                    customerIp = this.operation.data.clientIp,
                    userAgent = this.operation.data.userAgent,
                    retailerId = this.operation.principal.VoId,
                    market = market
                },
                bill = new Model.Billing.Bill()
                {
                    type = Model.Billing.EBillType.COMPLETE,
                    subscriptionType = Model.Billing.EBillSubscriptionType.MONTHLY
                }
            };

            if (data.activationType == Easy.Domain.Common.Enums.EActivationType.portDefault
                || data.activationType == Easy.Domain.Common.Enums.EActivationType.belatedPorting)
            {
                order.mnp = new Model.Mnp.Portation()
                {
                    portingDateType = data.mnp.portingDateType,
                    msisdn = data.config.msisdn,
                    network = data.mnp.network,
                    provider = data.mnp.provider,
                    portingConsent = data.mnp.portingConsent,
                    firstname = data.customer.firstname,
                    surname = data.customer.surname,
                    birthDate = data.customer.birthday.Value.ToString(Defaults.DefaultDateFormatIso)
                };

                if (data.activationType == Easy.Domain.Common.Enums.EActivationType.belatedPorting)
                {
                    order.productOrderContext = order.orderContext.ShallowCopy();
                    order.orderContext = null;
                    order.payment = null;
                    order.identification = null;
                    order.bill = null;
                    order.customer = null;
                    order.consent = null;
                }
            }
            else if (data.activationType == Easy.Domain.Common.Enums.EActivationType.updateContract)
            {
                order.productOrderContext = order.orderContext.ShallowCopy();
                order.orderContext = null;
                order.payment = null;
                order.identification = null;
                order.bill = null;
                order.customer = null;
            }

            order.product = new Model.Store.Product();

            if (data.activationType == Easy.Domain.Common.Enums.EActivationType.bookService)
            {
                order.payment = null;
                order.identification = null;
                order.bill = null;
                order.customer = null;
                order.consent = null;
            }
            else
            {
                if (market == EMarket.PUA)
                {
                    order.deferredIdentification = new Model.Customer.Identification()
                    {
                        nationality = "DEU",
                        medium = Model.Customer.EIdCardMedium.IDC
                    };

                    order.retailerIdentification = new Model.Customer.Identification()
                    {
                        authority = data.customer.ident.authority,
                        medium = Model.Customer.EIdCardMedium.IDC,
                        number = data.customer.ident.number,
                        nationality = data.customer.ident.nationality,
                        validFrom = "2020-01-01",
                        validTo = "2030-01-01",
                        identPerson = "Stefan",
                        method = Model.Customer.EIdMethodType.store
                    };
                }
            }

            this.ApplySelection(data.activationType, order.product, data.selection);

            return order;
        }

        void ApplySelection(EActivationType activationType,
            Model.Store.Product target,
            Tree tree) {

            Tree options = null;

            if (activationType == EActivationType.bookService)
            {
                // directly
                options = tree;
            }
            else
            {
                // product/hardware
                options = tree.children[0].children[0];

                target.id = int.Parse(tree.children[0].id);

                if(tree.children[0].children[0].id != HardwareClasses.SIMONLY)
                    target.hardwareInfo = new Model.Store.Hardware()
                    {
                        hardwareClass = tree.children[0].children[0].id
                    };
            }

            foreach (var o in options.children)
            {
                var epm = this.epmPortfolio.options.Where(x => x.id == o.id).FirstOrDefault();

#if !DEBUG
                if (epm == null)
                    throw new EasyException(ErrorCodes.Booking.OptionMissingEpm);
#else 
                if (epm == null)
                    continue;
#endif

                if (epm.type == EServiceType.promotion)
                {
                    if (target.promotions == null)
                        target.promotions = new System.Collections.Generic.List<Model.Promotion>();

                    target.promotions.Add(new Model.Promotion()
                    {
                        id = int.Parse(o.id)
                    });
                }
                else
                {
                    if (target.options == null)
                        target.options = new System.Collections.Generic.List<Model.Store.TariffOption>();

                    target.options.Add(new Model.Store.TariffOption()
                    {
                        id = o.id
                    });
                }
            }
        }

        EMarket GetMarket(string id) {
            return this.epmPortfolio.products
                .Where(x => x.id == id).First().creditDebitType == ECreditDebitType.postpaid ? 
                    EMarket.PUC : EMarket.PUA;
        }
    }

    public class OrderInitiateRequest : OteloBaseRequest
    {
        public OrderInitiateRequest(OrderDTO order)
        {
            this.url = $"/product-order/initiate";
            this.method = System.Net.Http.HttpMethod.Post;
        }
    }

    public class OrderDocumentsRequest : OteloBaseRequest
    {
        public OrderDocumentsRequest(string processId)
        {
            this.url = $"/product-order/{processId}/documents";
            this.method = System.Net.Http.HttpMethod.Get;
        }
    }

    public class OrderConfirmRequest : OteloBaseRequest
    {
        public OrderConfirmRequest(string processId)
        {
            this.url = $"/product-order/{processId}/documents";
            this.method = System.Net.Http.HttpMethod.Get;
        }
    }
}
