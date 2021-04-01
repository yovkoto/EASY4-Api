namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Consent;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Light.Easy.Web.Otelo.Domain.Model.Document;
    using System.Collections.Generic;

    public class CustomerUpdatePaymentResponse : OteloBaseResponse, IApiResponse<Model.Customer.Payment>
    {
        public new Model.Customer.Payment data { get; set; }
    }
}
