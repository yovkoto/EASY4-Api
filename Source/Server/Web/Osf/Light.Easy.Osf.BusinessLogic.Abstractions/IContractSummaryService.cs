namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Osf.Domain.DocumentModels;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IContractSummaryService
    {
        Task<ContractSummaryResult> Process(OperationContext context, bool sendToLig);

        Task<ContractSummaryResult> Prepare(OperationContext context);
    }

    public class ContractSummaryResult
    {
        public LigDataModel Lig { get; set; }

        public List<string> DebugInformation { get; set; } = new List<string>();

        public cs cs { get; set; }
    }
}