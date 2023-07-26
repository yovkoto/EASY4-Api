namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model.Legacy;

    public class RevokeRenewContractResponse : OteloBaseResponse, IApiResponse<RevokeRenewContract>, ICancelable
    {
        public new RevokeRenewContract Data { get; set; }

        public bool Cancelable { get; set; }
    }
}
