namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Consent;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using Light.Easy.Web.Otelo.Domain.Model.Document;
    using System.Collections.Generic;

    public class CustomerUpdatePaymentResponse : OteloBaseResponse, IApiResponse<PaymentDTO>
    {
        public new PaymentDTO data { get; set; }
    }
}
