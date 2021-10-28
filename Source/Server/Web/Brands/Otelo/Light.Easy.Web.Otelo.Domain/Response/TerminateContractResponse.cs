namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model.Legacy;

    public class TerminateContractResponse : OteloBaseResponse, IApiResponse<TerminateContract>, ICancelable
    {
        public new TerminateContract Data { get; set; }
        public bool Cancelable { get; set; }
    }
}
