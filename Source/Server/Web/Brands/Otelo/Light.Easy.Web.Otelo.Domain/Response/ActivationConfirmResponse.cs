namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;

    public class ActivationConfirmResponse : OteloBaseResponse, IApiResponse<OrderConfirmed>
    {
        public new OrderConfirmed Data { get; set; }
    }
}
