namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Light.Easy.Web.Otelo.Domain.Model.Mnp;
    using System.Net.Http;

    public class CustomerRequest : OteloBaseRequest
    {
        public CustomerRequest(OperationContext context)
            : base(context)
        {
            CustomerLogin login = this.Operation.Model as CustomerLogin;
            this.AuthRequired = true;
            this.Url = $"/customers/{login.Username}?channel={Channel}";
            this.Method = HttpMethod.Get;
        }
    }

    public class CustomerContractDismissalCancellationRequest : OteloBaseRequest
    {
        public CustomerContractDismissalCancellationRequest(OperationContext context, string msisdn)
            : base(context)
        {
            this.Url = $"/customers/{msisdn}/contract-dismissal?channel={OteloBaseRequest.Channel}";

            this.AuthRequired = true;
        }
    }

    public class CustomerContractTerminationCancellationRequest : OteloBaseRequest
    {
        public CustomerContractTerminationCancellationRequest(OperationContext context, string msisdn)
            : base(context)
        {
            this.Url = $"/customers/{msisdn}/contract-termination?channel={OteloBaseRequest.Channel}";

            this.AuthRequired = true;
        }
    }

    public class CustomerAuthorizationRequest : OteloBaseRequest
    {
        public CustomerAuthorizationRequest(OperationContext context)
            : base(context)
        {
            CustomerLogin login = this.Operation.Model as CustomerLogin;
            this.AuthRequired = true;
            this.Url = $"/customers/{login.Username}/authorization/auth-options?channel={Channel}";
            this.Method = HttpMethod.Get;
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
        public CustomerGdprRequest(OperationContext context, bool update)
            : base(context)
        {
            CustomerLogin login = this.Operation.Model as CustomerLogin;
            this.AuthRequired = true;
            this.Url = $"/customers/{login.Username}/gdpr_data?channel={OteloBaseRequest.Channel}";
            this.Method = update ? HttpMethod.Post : HttpMethod.Get;

            if (update)
            {
                this.Model = new { password = login.Password };
            }
        }
    }

    public class CustomerEmailStatusRequest : OteloBaseRequest
    {
        /// <summary>
        /// Will get  the EmailValidation
        /// </summary>
        /// <param name="context"></param>
        /// <param name="update">If true an update will be exec uted</param>
        public CustomerEmailStatusRequest(OperationContext context)
            : base(context)
        {
            CustomerLogin login = this.Operation.Model as CustomerLogin;

            this.Url = $"/customers/{login.Username}/email-validation/status?channel={OteloBaseRequest.Channel}";
            this.Method = System.Net.Http.HttpMethod.Get;
            this.AuthRequired = true;
        }
    }

    public class CustomerEmailSendRequest : OteloBaseRequest
    {
        /// <summary>
        /// Will trigger EmailValidation
        /// </summary>
        /// <param name="context"></param>
        /// <param name="update">If true an update will be exec uted</param>
        public CustomerEmailSendRequest(OperationContext context)
            : base(context)
        {
            CustomerLogin login = this.Operation.Model as CustomerLogin;

            this.Url = $"/customers/{login.Username}/email-validation/send?channel={OteloBaseRequest.Channel}";
            this.Method = System.Net.Http.HttpMethod.Post;
            this.AuthRequired = true;
        }
    }

    public class UpdateEmailRequest : OteloBaseRequest
    {
        /// <summary>
        /// Will trigger Email Update
        /// </summary>
        /// <param name="context"></param>
        public UpdateEmailRequest(OperationContext context)
            : base(context)
        {
            this.Url = $"/customers/{context.ClientContext.ClientId}/email?channel={OteloBaseRequest.Channel}";
            this.Method = System.Net.Http.HttpMethod.Put;
            this.AuthRequired = true;
            this.Model = this.Operation.Model as UpdateEmail;
            this.SuccessCodes = new int[] { 200, 204 };
        }
    }

    public class CustomerEmailConfirmationRequest : OteloBaseRequest
    {
        /// <summary>
        /// Will get or update the EmailValidation
        /// </summary>
        /// <param name="context"></param>
        /// <param name="update">If true an update will be exec uted</param>
        public CustomerEmailConfirmationRequest(OperationContext context, bool update)
            : base(context)
        {
            CustomerLogin login = this.Operation.Model as CustomerLogin;

            this.Url = $"/customers/{login.Username}/gdpr_data?channel={OteloBaseRequest.Channel}";
            this.Method = update ? System.Net.Http.HttpMethod.Post : System.Net.Http.HttpMethod.Get;
            this.AuthRequired = true;

            if (update)
            {
                this.Model = new { password = login.Password };
            }
        }
    }

    public class CustomerUpdateAddressRequest : OteloBaseRequest
    {
        /// <summary>
        /// Will update the custpmers address
        /// </summary>
        /// <param name="context"></param>
        /// <param name="update">If true an update will be exec uted</param>
        public CustomerUpdateAddressRequest(OperationContext context)
            : base(context)
        {
            CustomerLogin login = this.Operation.Model as CustomerLogin;

            this.Url = $"/customers/{login.Username}/address?channel={OteloBaseRequest.Channel}";
            this.Method = System.Net.Http.HttpMethod.Put;
            this.AuthRequired = true;
        }
    }

    public class CustomerConsentsRequest : CustomerRequest
    {
        public CustomerConsentsRequest(OperationContext context, bool update)
            : base(context)
        {
            CustomerLogin login = this.Operation.Model as CustomerLogin;
            this.AuthRequired = true;
            this.Url = $"/customers/{login.Username}/consents/?channel={OteloBaseRequest.Channel}";
            if (update)
            {
                this.Method = HttpMethod.Patch;
            }
            else
            {
                this.Method = HttpMethod.Get;
            }
        }
    }

    public class CustomerConsumptionRequest : CustomerRequest
    {
        public CustomerConsumptionRequest(OperationContext context)
            : base(context)
        {
            CustomerLogin login = this.Operation.Model as CustomerLogin;
            this.AuthRequired = true;
            this.Url = $"/customers/{login.Username}/consumption/summary?channel={OteloBaseRequest.Channel}";
            this.Method = HttpMethod.Get;
        }
    }

    public class CustomerDocumentsGetRequest : CustomerRequest
    {
        public CustomerDocumentsGetRequest(OperationContext context)
            : base(context)
        {
            CustomerLogin login = this.Operation.Model as CustomerLogin;
            this.AuthRequired = true;

            // if(context.type == Easy.Domain.Common.Enums.ERequestType.loadCustomerDocuments)
            this.Url = $"/customers/{login.Username}/documents?channel={OteloBaseRequest.Channel}";

            // else
            //    this.url = $"/customers/{doc.login.username}/documents/{doc.type.ToString()}/{doc.id}";
            this.Method = HttpMethod.Get;
        }
    }

    public class CustomerDocumentDownloadRequest : CustomerRequest
    {
        public CustomerDocumentDownloadRequest(OperationContext context)
            : base(context)
        {
            Model.Document.Document doc = this.Operation.Model as Model.Document.Document;

            this.Url = $"/customers/{doc.login.Username}/documents/{doc.Type.ToString()}/{doc.Id}";

            this.Method = HttpMethod.Get;
        }
    }

    public class CustomerContractDismissalRequest : OteloBaseRequest
    {
        public CustomerContractDismissalRequest(OperationContext context)
            : base(context)
        {
            var data = this.Operation.Model as OrderConfirm;
            this.Url = $"/customers/{data.Msisdn}/contract-dismissal";
            this.Method = HttpMethod.Get;
        }
    }

    public class CustomerContractTerminationRequest : OteloBaseRequest
    {
        public CustomerContractTerminationRequest(OperationContext context)
            : base(context)
        {
            var data = this.Operation.Model as OrderConfirm;
            this.Url = $"/customers/{data.Msisdn}/contract-termination";
            this.Method = HttpMethod.Get;
        }
    }

    public class CustomerBelatedPorting : OteloBaseRequest
    {
        public CustomerBelatedPorting(OperationContext context)
            : base(context)
        {
            Portation data = this.Operation.Model as Portation;
            this.Url = $"/customers/{data.Login.Username}/belated-porting?channel={OteloBaseRequest.Channel}";
            this.Method = HttpMethod.Post;
            this.Model = data;
        }
    }

    public class CustomerBookedProductsRequest : OteloBaseRequest
    {
        public CustomerBookedProductsRequest(OperationContext context)
            : base(context)
        {
            this.AuthRequired = true;
            CustomerLogin login = this.Operation.Model as CustomerLogin;
            this.Url = $"/customers/{login.Username}/booked-products?channel={OteloBaseRequest.Channel}";
            this.Method = HttpMethod.Get;
        }
    }

    public class CustomerOptionsRequest : OteloBaseRequest
    {
        private string retailerId;

        public CustomerOptionsRequest(OperationContext context)
            : base(context)
        {
            this.AuthRequired = true;
            CustomerLogin login = this.Operation.Model as CustomerLogin;
            this.retailerId = context.Principal.VoId;
            this.Url = $"/customers/{login.Username}/tariffoptions?channel={OteloBaseRequest.Channel}&retailerId={this.retailerId}";
        }
    }

    public class CustomerPaymentRequest : OteloBaseRequest
    {
        private string retailerId;

        public CustomerPaymentRequest(OperationContext context)
            : base(context)
        {
            CustomerLogin login = this.Operation.Model as CustomerLogin;
            this.retailerId = context.Principal.VoId;
            this.AuthRequired = true;
            this.Url = $"/customers/{login.Username}/payment?channel={OteloBaseRequest.Channel}&retailerId={this.retailerId}";
        }
    }

    public class CustomerPromotionsRequest : OteloBaseRequest
    {
        private string retailerId;

        public CustomerPromotionsRequest(OperationContext context)
            : base(context)
        {
            this.AuthRequired = true;
            CustomerLogin login = this.Operation.Model as CustomerLogin;
            this.retailerId = context.Principal.VoId;
            this.Url = $"/customers/{login.Username}/bookable-products/available-promotions?market={EMarket.PUC}&channel={OteloBaseRequest.Channel}&retailerId={this.retailerId}";
        }
    }

    public class CustomerBookableProductsRequest : OteloBaseRequest
    {
        public CustomerBookableProductsRequest(OperationContext context)
            : base(context)
        {
            this.AuthRequired = true;
            CustomerLogin login = this.Operation.Model as CustomerLogin;
            this.Url = $"/customers/{login.Username}/bookable_products?channel={OteloBaseRequest.Channel}";
            this.Method = HttpMethod.Get;
        }
    }

    public class CustomerAvailablePromotions : OteloBaseRequest
    {
        public CustomerAvailablePromotions(OperationContext context)
            : base(context)
        {
            this.AuthRequired = true;
            CustomerLogin login = this.Operation.Model as CustomerLogin;
            this.Url = $"/customers/{login.Username}/bookable-products/available-promotions?channel={OteloBaseRequest.Channel}";
            this.Method = HttpMethod.Get;
        }
    }

    /// <summary>
    /// Model to start a new tw/vvl. Data model is <see cref="OrderDTO"/>
    /// </summary>
    public class CustomerOrderTariffInitiate : OteloBaseRequest
    {
        public CustomerOrderTariffInitiate(OperationContext context)
            : base(context)
        {
            var data = this.Operation.Model as OrderDTO;
            this.Url = $"/customers/{data.Customer.Login.Username}/booked-products/tariff/initiate?channel={OteloBaseRequest.Channel}";
            this.Method = HttpMethod.Put;
        }
    }

    /// <summary>
    /// Model to accomplish the Docuemtns request, after successfull TW/VVL. Data model is <see cref="OrderConfirm"/>
    /// </summary>
    public class CustomerOrderTariffDocuments : OteloBaseRequest
    {
        public CustomerOrderTariffDocuments(OperationContext context)
            : base(context)
        {
            var data = this.Operation.Model as OrderConfirm;
            this.Url = $"/customers/{data.Msisdn}/booked-products/tariff/{data.ProcessId}/documents?channel={OteloBaseRequest.Channel}";
            this.Method = HttpMethod.Get;
        }
    }

    /// <summary>
    /// Model to finalize an successfull TW/VVL. Data model is <see cref="OrderConfirm"/>
    /// </summary>
    public class CustomerOrderTariffConfirm : OteloBaseRequest
    {
        public CustomerOrderTariffConfirm(OperationContext context)
            : base(context)
        {
            var data = this.Operation.Model as OrderConfirm;
            this.Url = $"/customers/{data.Msisdn}/booked-products/tariff/{data.ProcessId}/confirm?channel={OteloBaseRequest.Channel}";
            this.Method = HttpMethod.Post;
            this.Model = data;
        }
    }

    /// <summary>
    /// Model to start a new tariffoption booking. Data model is <see cref="OrderDTO"/>
    /// </summary>
    public class CustomerOrderServicesInitiate : OteloBaseRequest
    {
        public CustomerOrderServicesInitiate(OperationContext context)
            : base(context)
        {
            var data = this.Operation.Model as OrderDTO;
            this.Url = $"/customers/{data.Customer.Login.Username}/booked-products/tariffoptions/initiate?channel={OteloBaseRequest.Channel}";
            this.Method = HttpMethod.Put;
        }
    }

    /// <summary>
    /// Model to accomplish the Docuemtns request, after successfull TW/VVL. Data model is <see cref="OrderConfirm"/>
    /// </summary>
    public class CustomerOrderServicesDocuments : OteloBaseRequest
    {
        public CustomerOrderServicesDocuments(OperationContext context)
            : base(context)
        {
            var data = this.Operation.Model as OrderConfirm;
            this.Url = $"/customers/{data.Msisdn}/booked-products/tariff/tariffoptions/{data.ProcessId}/documents?channel={OteloBaseRequest.Channel}";
            this.Method = HttpMethod.Get;
        }
    }

    /// <summary>
    /// Model to finalize an successfull TW/VVL. Data model is <see cref="OrderConfirm"/>
    /// </summary>
    public class CustomerOrderServicesConfirm : OteloBaseRequest
    {
        public CustomerOrderServicesConfirm(OperationContext context)
            : base(context)
        {
            var data = this.Operation.Model as OrderConfirm;
            this.Url = $"/customers/{data.Msisdn}/booked-products/tariff/tariffoptions/{data.ProcessId}/confirm?channel={OteloBaseRequest.Channel}";
            this.Method = HttpMethod.Post;
            this.Model = data;
        }
    }
}
