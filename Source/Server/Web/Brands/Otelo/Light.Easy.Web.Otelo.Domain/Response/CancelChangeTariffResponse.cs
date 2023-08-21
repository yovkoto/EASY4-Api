namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model.Legacy;

    public class CancelChangeTariffResponse : OteloBaseResponse, IApiResponse<CancelChangeTariff>, ICancelable
    {
        public new CancelChangeTariff Data { get; set; }

        public bool Cancelable { get; set; }
    }
}
