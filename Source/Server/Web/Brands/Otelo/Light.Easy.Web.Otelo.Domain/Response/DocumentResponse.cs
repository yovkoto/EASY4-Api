namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;

    public class DocumentResponse : OteloBaseResponse, IApiResponse<OrderDocument>
    {
        public OrderDocument data { get; set; }
    }
}
