namespace Light.Easy.Web.Cable.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Cable.Domain.Model;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class ContractSummaryResponse : CableBaseResponse, IApiResponse<ContractSummary>
    {
        public ContractSummary data { get; set; }

    }
}
