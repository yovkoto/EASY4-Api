namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model.Legacy;

    public class ImeiRegisterResponse : OteloBaseResponse, IApiResponse<ImeiRegister>
    {
        public new ImeiRegister Data { get; set; }
    }
}
