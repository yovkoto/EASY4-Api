using Light.Easy.Brand.Abstractions;
using Light.Easy.Domain.Data.DTO;

namespace Light.Easy.Web.Otelo.Domain.Response
{
    public class ContractTerminateResponse : OteloBaseResponse, IApiResponse<ContractTerminateDTO>
    {
        public new ContractTerminateDTO Data { get; set; }
    }

    public class ContractDismissalResponse : OteloBaseResponse, IApiResponse<ContractDismissalDTO>
    {
        public new ContractDismissalDTO Data { get; set; }
    }
}
