namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;

    public class ActivationInitiateResponse : OteloBaseResponse, IApiResponse<OrderInitiated>
    {
        public new OrderInitiated Data { get; set; }
    }
}
