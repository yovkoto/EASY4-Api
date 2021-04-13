namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;
    using Light.Easy.Web.Otelo.Domain.Model.Base;
    using Light.Easy.Domain.Security;
    using System.Linq;
    using Light.Easy.Domain.Common.Enums;

    public class OrderRequest : OteloBaseRequest
    {
        public OrderRequest(OperationContext operation) : base(operation)
        {
            this.url = $"/product-order/initiate?channel={OteloBaseRequest.Channel}";// &retailerId={operation.principal.VoId}";
            this.method = System.Net.Http.HttpMethod.Post;

            this.model = this.PrepareModel();
        }

        Order PrepareModel()
        {
            OrderDTO data = this.operation.model as OrderDTO;

            //todo: take the market from tariffid
            EMarket market = EMarket.PUC;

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
                    type = data.customer.payment.type == Easy.Domain.Common.Enums.EPaymentType.bank ? Model.Base.EPaymentType.BankAccount : Model.Base.EPaymentType.PrePayment,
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
                    contractTermsAccepted = data.customer.consent.contractTerms,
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
            else if (data.activationType == Easy.Domain.Common.Enums.EActivationType.existingCustomer)
            {
                order.productOrderContext = order.orderContext.ShallowCopy();
                order.orderContext = null;
                order.payment = null;
                order.identification = null;
                order.bill = null;
                order.customer = null;
            }

            if (data.activationType == Easy.Domain.Common.Enums.EActivationType.bookService)
            {
                order.product = new Model.Store.Product()
                {
                    options = data.selections.children.Select(x => new Model.Store.TariffOption() {
                        id = x.value.id
                    }).ToList()
                };

                order.payment = null;
                order.identification = null;
                order.bill = null;
                order.customer = null;
                order.consent = null;
            }
            else
            {
                order.product = new Model.Store.Product()
                {
                    id = int.Parse(data.selections.children[0].value.id)
                };

                // hardware only for postpaid
                if (market == EMarket.PUC)
                    order.product.hardwareInfo = data.selections.children[0].children[0].value.id == HardwareClasses.SIMONLY ? null : new Model.Store.Hardware()
                    {
                        hardwareClass = data.selections.children[0].children[0].value.id
                    };
                else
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

            return order;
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
