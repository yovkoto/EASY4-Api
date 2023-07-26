namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;

    public class ActivationCheckResponse : OteloBaseResponse, IApiResponse<PreactiveCard>
    {
        public new PreactiveCard Data { get; set; }

        // public void SetData(IEnumerable<Tariff> data) { this.bookableTariffs = data; }
    }
}
