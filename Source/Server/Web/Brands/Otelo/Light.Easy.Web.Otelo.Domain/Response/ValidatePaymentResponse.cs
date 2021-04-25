namespace Light.Easy.Web.Otelo.Domain.Request
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Response;

    public class ValidatePaymentResponse : OteloBaseResponse, IApiResponse<Model.Validation.Payment>
    {
        public new Model.Validation.Payment Data { get; set; }
    }
}
