namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model.Consent;

    public class ConsentsResponse : OteloBaseResponse, IApiResponse<Consents>
    {
        public new Consents data { get; set; }
    }
}
