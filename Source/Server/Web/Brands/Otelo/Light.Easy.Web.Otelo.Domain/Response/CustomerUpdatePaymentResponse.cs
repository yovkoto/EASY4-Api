namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Data.DTO;

    public class CustomerUpdatePaymentResponse : OteloBaseResponse, IApiResponse<PaymentDTO>
    {
        public new PaymentDTO data { get; set; }
    }
}
