namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model.Mnp;

    public class MnpStatusCheckResponse : OteloBaseResponse, IApiResponse<MnpInfo>
    {
        public new MnpInfo Data { get; set; }
    }
}
