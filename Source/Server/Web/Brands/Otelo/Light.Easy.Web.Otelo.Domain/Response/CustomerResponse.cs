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
        public new Model.Customer.Customer data { get; set; }
    }

    public class CustomerConsumptionResponse : OteloBaseResponse, IApiResponse<Model.Customer.Consumption>
    {
        public new Consumption data { get; set; }
    }

    public class CustomerContractTerminationCancellationResponse : OteloBaseResponse, IApiResponse<Model.Customer.CustomerContractTerminationCancellation>
    {
        public new CustomerContractTerminationCancellation data { get; set; }
    }

    public class CustomerContractDismissalCancellationResponse : OteloBaseResponse, IApiResponse<Model.Customer.CustomerContractDismissalCancellation>
    {
        public new CustomerContractDismissalCancellation data { get; set; }
    }

    public class CustomerConsentsGetResponse : OteloBaseResponse, IApiResponse<Consents>
    {
        public new Consents data { get; set; }
    }

    public class CustomerEmailConfirmationResponse : OteloBaseResponse, IApiResponse<EmailConfirmation>
    {
        public new EmailConfirmation data { get; set; }
    }

    public class CustomerEmailStatusResponse : OteloBaseResponse, IApiResponse<EmailConfirmation>
    {
        public new EmailConfirmation data { get; set; }
    }

    public class CustomerEmailSendResponse : OteloBaseResponse, IApiResponse<EmailConfirmation>
    {
        public new EmailConfirmation data { get; set; }
    }

    public class CustomerGdprGetResponse : OteloBaseResponse, IApiResponse<Gdpr>
    {
        public new Gdpr data { get; set; }
    }

    public class CustomerDocumentsResponse : OteloBaseResponse, IApiResponse<DocumentList>
    {
        public new DocumentList data { get; set; }
    }

    public class CustomerOptionsResponse : OteloBaseResponse, IApiResponse<List<Model.Store.TariffOption>>
    {
        public new List<Model.Store.TariffOption> data { get; set; }
    }

    public class CustomerAvailablePromotionsResponse : OteloBaseResponse, IApiResponse<Model.Customer.AvailablePromotions>
    {
        public new AvailablePromotions data { get; set; }
    }

    public class CustomerBookedProductsResponse : OteloBaseResponse, IApiResponse<BookedProduct>
    {
        public new BookedProduct data { get; set; }
    }

    public class CustomerBookableProductsResponse : OteloBaseResponse, IApiResponse<BookableProducts>
    {
        public new BookableProducts data { get; set; }
    }

    public class CustomerPromotionsResponse : OteloBaseResponse, IApiResponse<PromotionList>
    {
        public new PromotionList data { get; set; }
    }

    public class CustomerPaymentResponse : OteloBaseResponse, IApiResponse<Payment>
    {
        public new Payment data { get; set; }
    }
}
