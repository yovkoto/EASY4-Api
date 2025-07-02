namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Consent;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Light.Easy.Web.Otelo.Domain.Model.Document;
    using System.Collections.Generic;

    public class CustomerResponse : OteloBaseResponse, IApiResponse<Model.Customer.Customer>
    {
        public new Model.Customer.Customer Data { get; set; }
    }

    public class CustomerConsumptionResponse : OteloBaseResponse, IApiResponse<Model.Customer.Consumption>
    {
        public new Consumption Data { get; set; }
    }

    public class CustomerContractTerminationCancellationResponse : OteloBaseResponse, IApiResponse<Model.Customer.CustomerContractTerminationCancellation>
    {
        public new CustomerContractTerminationCancellation Data { get; set; }
    }

    public class CustomerContractDismissalCancellationResponse : OteloBaseResponse, IApiResponse<Model.Customer.CustomerContractDismissalCancellation>
    {
        public new CustomerContractDismissalCancellation Data { get; set; }
    }

    public class CustomerConsentsGetResponse : OteloBaseResponse, IApiResponse<CustomerConsentsModel>
    {
        public new CustomerConsentsModel Data { get; set; }
    }

    public class CustomerEmailConfirmationResponse : OteloBaseResponse, IApiResponse<EmailConfirmation>
    {
        public new EmailConfirmation Data { get; set; }
    }

    public class CustomerEmailStatusResponse : OteloBaseResponse, IApiResponse<EmailConfirmation>
    {
        public new EmailConfirmation Data { get; set; }
    }

    public class CustomerEmailSendResponse : OteloBaseResponse, IApiResponse<EmailConfirmation>
    {
        public new EmailConfirmation Data { get; set; }
    }

    public class CustomerUpdateEmailResponse : OteloBaseResponse, IApiResponse<UpdateEmail>
    {
        public new UpdateEmail Data { get; set; }
    }

    public class CustomerGdprGetResponse : OteloBaseResponse, IApiResponse<Gdpr>
    {
        public new Gdpr Data { get; set; }
    }

    public class CustomerDocumentsResponse : OteloBaseResponse, IApiResponse<DocumentList>
    {
        public new DocumentList Data { get; set; }
    }

    public class CustomerOptionsResponse : OteloBaseResponse, IApiResponse<List<Model.Store.TariffOption>>
    {
        public new List<Model.Store.TariffOption> Data { get; set; }
    }

    public class CustomerAvailablePromotionsResponse : OteloBaseResponse, IApiResponse<Model.Customer.AvailablePromotions>
    {
        public new AvailablePromotions Data { get; set; }
    }

    public class CustomerBookedProductsResponse : OteloBaseResponse, IApiResponse<BookedProduct>
    {
        public new BookedProduct Data { get; set; }
    }

    public class CustomerBookableProductsResponse : OteloBaseResponse, IApiResponse<BookableProducts>
    {
        public new BookableProducts Data { get; set; }
    }

    public class CustomerPromotionsResponse : OteloBaseResponse, IApiResponse<List>
    {
        public new List Data { get; set; }
    }

    public class CustomerPaymentResponse : OteloBaseResponse, IApiResponse<Payment>
    {
        public new Payment Data { get; set; }
    }
}
