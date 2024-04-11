namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model.Legacy;

    public class TerminateContractGetResponse : OteloBaseResponse, IApiResponse<TerminateContractGet>, ICancelable
    {
        public new TerminateContractGet Data { get; set; }

        public bool Cancelable { get; set; }
    }

    public class TerminateContractPutResponse : OteloBaseResponse, IApiResponse<TerminateContractPut>, ICancelable
    {
        public new TerminateContractPut Data { get; set; }

        public bool Cancelable { get; set; }
    }
}
