namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Web.Otelo.Domain.Model.Consent;

    public class ConsentsResponse : OteloBaseResponse, IApiResponse<ConsentsModel>
    {
        public new ConsentsModel Data { get; set; }
    }

    public class ConsentsUnpdateResponse : OteloBaseResponse, IApiResponse<EmptyDTO>
    {
        public new EmptyDTO Data { get; set; }
    }
}