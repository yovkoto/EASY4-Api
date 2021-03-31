namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;
    using Light.Easy.Web.Otelo.Domain.Model.Mnp;

    public class CustomerRequest : OteloBaseRequest
    {
        public CustomerRequest(OperationContext context) : base(context)
        {
            CustomerLogin login = this.operation.model as CustomerLogin;
            this.url = $"/customers/{login.username}?channel={OteloBaseRequest.Channel}";
            this.method = System.Net.Http.HttpMethod.Get;
            this.authRequired = true;
        }
    }

    /// <summary>
    /// Model to start a new tw/vvl. Data model is <see cref="CustomerLogin"/>
    /// </summary>
    public class CustomerGdprRequest : OteloBaseRequest
    {
        /// <summary>
        /// Will get or update the Gdprs
        /// </summary>
        /// <param name="context"></param>
        /// <param name="update">If true an update will be exec uted</param>
        public CustomerGdprRequest(OperationContext context, bool update) : base(context)
        {
            CustomerLogin login = this.operation.model as CustomerLogin;

            this.url = $"/customers/{login.username}/gdpr_data?channel={OteloBaseRequest.Channel}";
            this.method = update ? System.Net.Http.HttpMethod.Post : System.Net.Http.HttpMethod.Get;
            this.authRequired = true;

            if (update)
            {
                this.model = new { password = login.password };
            }
        }
    }

    public class CustomerEmailConfirmationRequest : OteloBaseRequest
    {
        /// <summary>
        /// Will get or update the EmailValidation
        /// </summary>
        /// <param name="context"></param>
        /// <param name="update">If true an update will be exec uted</param>
        public CustomerEmailConfirmationRequest(OperationContext context, bool update) : base(context)
        {
            CustomerLogin login = this.operation.model as CustomerLogin;

            this.url = $"/customers/{login.username}/gdpr_data?channel={OteloBaseRequest.Channel}";
            this.method = update ? System.Net.Http.HttpMethod.Post : System.Net.Http.HttpMethod.Get;
            this.authRequired = true;

            if (update)
            {
                this.model = new { password = login.password };
            }
        }
    }

    public class CustomerConsentsRequest : CustomerRequest
    {
        public CustomerConsentsRequest(OperationContext context, bool update) : base(context)
        {
            CustomerLogin login = this.operation.model as CustomerLogin;

            if (update)
            {
                this.url = $"/customers/{login.username}/consents/?channel={OteloBaseRequest.Channel}";
                this.method = System.Net.Http.HttpMethod.Patch;
            }
            else
            {
                this.url = $"/customers/{login.username}/consents/?channel={OteloBaseRequest.Channel}";
                this.method = System.Net.Http.HttpMethod.Get;
            }

            this.authRequired = true;
        }
    }

    public class CustomerConsumptionRequest : CustomerRequest
    {
        public CustomerConsumptionRequest(OperationContext context) : base(context)
        {
            CustomerLogin login = this.operation.model as CustomerLogin;
            this.url = $"/customers/{login.username}/consumption/summary?channel={OteloBaseRequest.Channel}";
            this.method = System.Net.Http.HttpMethod.Get;
            this.authRequired = true;
        }
    }

    public class CustomerDocumentsGetRequest : CustomerRequest
    {
        public CustomerDocumentsGetRequest(OperationContext context) : base(context)
        {
            CustomerLogin login = this.operation.model as CustomerLogin;

            //if(context.type == Easy.Domain.Common.Enums.ERequestType.loadCustomerDocuments)
            this.url = $"/customers/{login.username}/documents?channel={OteloBaseRequest.Channel}";
            //else
            //    this.url = $"/customers/{doc.login.username}/documents/{doc.type.ToString()}/{doc.id}";

            this.method = System.Net.Http.HttpMethod.Get;
            this.authRequired = true;
        }
    }

    public class CustomerDocumentDownloadRequest : CustomerRequest
    {
        public CustomerDocumentDownloadRequest(OperationContext context) : base(context)
        {
            Model.Document.Document doc = this.operation.model as Model.Document.Document;

            this.url = $"/customers/{doc.login.username}/documents/{doc.type.ToString()}/{doc.id}";

            this.method = System.Net.Http.HttpMethod.Get;
            this.authRequired = true;
        }
    }

    public class CustomerBelatedPorting : OteloBaseRequest
    {
        public CustomerBelatedPorting(OperationContext context) : base(context)
        {
            Portation data = this.operation.model as Portation;
            this.url = $"/customers/{data.login.username}/belated-porting?channel={OteloBaseRequest.Channel}";
            this.method = System.Net.Http.HttpMethod.Post;
            this.model = data;
            this.authRequired = true;
        }
    }

    public class CustomerBookedProductsRequest : OteloBaseRequest
    {
        public CustomerBookedProductsRequest(OperationContext context) : base(context)
        {
            CustomerLogin login = this.operation.model as CustomerLogin;
            this.url = $"/customers/{login.username}/booked-products?channel={OteloBaseRequest.Channel}";
            this.method = System.Net.Http.HttpMethod.Get;
            this.authRequired = true;
        }
    }

    public class CustomerPaymentRequest : OteloBaseRequest
    {
        string retailerId;

        public CustomerPaymentRequest(OperationContext context) : base(context)
        {
            CustomerLogin login = this.operation.model as CustomerLogin;
            this.retailerId = context.principal.VoId;
            this.authRequired = true;
            this.url = $"/customers/{login.username}/payment?channel={OteloBaseRequest.Channel}&retailerId={this.retailerId}";
        }
    }

    public class CustomerPromotionsRequest : OteloBaseRequest
    {
        string retailerId;

        public CustomerPromotionsRequest(OperationContext context) : base(context)
        {
            CustomerLogin login = this.operation.model as CustomerLogin;
            this.retailerId = context.principal.VoId;
            this.authRequired = true;
            this.url = $"/customers/{login.username}/bookable-products/available-promotions?market={EMarket.PUC}&channel={OteloBaseRequest.Channel}&retailerId={this.retailerId}";
        }
    }

    public class CustomerBookableProductsRequest : OteloBaseRequest
    {
        public CustomerBookableProductsRequest(OperationContext context) : base(context)
        {
            CustomerLogin login = this.operation.model as CustomerLogin;
            this.url = $"/customers/{login.username}/bookable_products?channel={OteloBaseRequest.Channel}";
            this.method = System.Net.Http.HttpMethod.Get;
            this.authRequired = true;
        }
    }

    public class CustomerAvailablePromotions : OteloBaseRequest
    {
        public CustomerAvailablePromotions(OperationContext context) : base(context)
        {
            CustomerLogin login = this.operation.model as CustomerLogin;
            this.url = $"/customers/{login.username}/bookable-products/available-promotions?channel={OteloBaseRequest.Channel}";
            this.method = System.Net.Http.HttpMethod.Get;
            this.authRequired = true;
        }
    }

    /// <summary>
    /// Model to start a new tw/vvl. Data model is <see cref="OrderDTO"/>
    /// </summary>
    public class CustomerOrderTariffInitiate : OteloBaseRequest
    {
        public CustomerOrderTariffInitiate(OperationContext context) : base(context)
        {
            var data = this.operation.model as OrderDTO;
            this.url = $"/customers/{data.customer.login.username}/booked-products/tariff/initiate?channel={OteloBaseRequest.Channel}";
            this.method = System.Net.Http.HttpMethod.Put;
            this.authRequired = true;
        }
    }

    /// <summary>
    /// Model to accomplish the Docuemtns request, after successfull TW/VVL. Data model is <see cref="OrderConfirm"/>
    /// </summary>
    public class CustomerOrderTariffDocuments : OteloBaseRequest
    {
        public CustomerOrderTariffDocuments(OperationContext context) : base(context)
        {
            var data = this.operation.model as OrderConfirm;
            this.url = $"/customers/{data.msisdn}/booked-products/tariff/{data.processId}/documents/initiate?channel={OteloBaseRequest.Channel}";
            this.method = System.Net.Http.HttpMethod.Get;
            this.authRequired = true;
        }
    }

    /// <summary>
    /// Model to finalize an successfull TW/VVL. Data model is <see cref="OrderConfirm"/>
    /// </summary>
    public class CustomerOrderTariffConfirm : OteloBaseRequest
    {
        public CustomerOrderTariffConfirm(OperationContext context) : base(context)
        {
            var data = this.operation.model as OrderConfirm;
            this.url = $"/customers/{data.msisdn}/booked-products/tariff/{data.processId}/confirm?channel={OteloBaseRequest.Channel}";
            this.method = System.Net.Http.HttpMethod.Post;
            this.authRequired = true;
            this.model = data;
        }
    }

    /// <summary>
    /// Model to start a new tariffoption booking. Data model is <see cref="OrderDTO"/>
    /// </summary>
    public class CustomerOrderServicesInitiate : OteloBaseRequest
    {
        public CustomerOrderServicesInitiate(OperationContext context) : base(context)
        {
            var data = this.operation.model as OrderDTO;
            this.url = $"/customers/{data.customer.login.username}/booked-products/tariffoptions/initiate?channel={OteloBaseRequest.Channel}";
            this.method = System.Net.Http.HttpMethod.Put;
            this.authRequired = true;
        }
    }

    /// <summary>
    /// Model to accomplish the Docuemtns request, after successfull TW/VVL. Data model is <see cref="OrderConfirm"/>
    /// </summary>
    public class CustomerOrderServicesDocuments : OteloBaseRequest
    {
        public CustomerOrderServicesDocuments(OperationContext context) : base(context)
        {
            var data = this.operation.model as OrderConfirm;
            this.url = $"/customers/{data.msisdn}/booked-products/tariff/tariffoptions/{data.processId}/documents?channel={OteloBaseRequest.Channel}";
            this.method = System.Net.Http.HttpMethod.Get;
            this.authRequired = true;
        }
    }

    /// <summary>
    /// Model to finalize an successfull TW/VVL. Data model is <see cref="OrderConfirm"/>
    /// </summary>
    public class CustomerOrderServicesConfirm : OteloBaseRequest
    {
        public CustomerOrderServicesConfirm(OperationContext context) : base(context)
        {
            var data = this.operation.model as OrderConfirm;
            this.url = $"/customers/{data.msisdn}/booked-products/tariff/tariffoptions/{data.processId}/confirm?channel={OteloBaseRequest.Channel}";
            this.method = System.Net.Http.HttpMethod.Post;
            this.authRequired = true;
            this.model = data;
        }
    }
}
