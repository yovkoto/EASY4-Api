namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Brand.Domain;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;
    using Light.Easy.Web.Otelo.Domain.Model.Document;

    public class CustomerRequest : OteloBaseRequest
    {
        public CustomerRequest(OperationContext context) : base(context)
        {
            CustomerLogin login = this.operation.model as CustomerLogin;
            this.url = $"/customers/{login.username}";
            this.method = System.Net.Http.HttpMethod.Get;
            this.authRequired = true;
        }
    }

    /// <summary>
    /// Model to start a new tw/vvl. Data model is <see cref="CustomerLogin"/>
    /// </summary>
    public class CustomerGdprRequest : OteloBaseRequest
    {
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


    public class CustomerConsumptionRequest : CustomerRequest
    {
        public CustomerConsumptionRequest(OperationContext context) : base(context)
        {
            CustomerLogin login = this.operation.model as CustomerLogin;
            this.url = $"/customers/{login.username}/consumption/summary";
            this.method = System.Net.Http.HttpMethod.Get;
            this.authRequired = true;
        }
    }

    public class CustomerDocuments : CustomerRequest
    {
        public CustomerDocuments(OperationContext context) : base(context)
        {
            Model.Document.Document doc = this.operation.model as Model.Document.Document;

            if(context.type == Easy.Domain.Common.Enums.ERequestType.loadCustomerDocuments)
                this.url = $"/customers/{doc.login.username}/documents";
            else
                this.url = $"/customers/{doc.login.username}/documents/{doc.type.ToString()}/{doc.id}";

            this.method = System.Net.Http.HttpMethod.Get;
            this.authRequired = true;
        }
    }

    public class CustomerBookableProducts : OteloBaseRequest {
        public CustomerBookableProducts(OperationContext context) : base(context)
        {
            CustomerLogin login = this.operation.model as CustomerLogin;
            this.url = $"/customers/{login.username}/bookable_products?channel={OteloBaseRequest.Channel}";
            this.method = System.Net.Http.HttpMethod.Get;
            this.authRequired = true;
        }
    }

    public class CustomerBookablePromotions : OteloBaseRequest
    {
        public CustomerBookablePromotions(OperationContext context) : base(context)
        {
            CustomerLogin login = this.operation.model as CustomerLogin;
            this.url = $"/customers/{login.username}/bookable_products/available-promotions?channel={OteloBaseRequest.Channel}";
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
    public class CustomerOrderTariffDocuments : OteloBaseRequest {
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
    public class CustomerOrderTariffConfirm : OteloBaseRequest {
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
