namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model.Consent;

    public class ConsentsResponse : OteloBaseResponse, IApiResponse<ConsentsModel>
    {
        public new ConsentsModel Data { get; set; }
    }
}
