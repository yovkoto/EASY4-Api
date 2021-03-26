namespace Light.Easy.Web.Cable.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Cable.Domain.Model;

    public class ContractSummaryResponse : CableBaseResponse, IApiResponse<ContractSummary>
    {
        ContractSummary IApiResponse<ContractSummary>.data { get; set; }
    }
}
