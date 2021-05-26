namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Osf.Domain.DocumentModels;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IContractSummaryService
    {
        /// <summary>
        /// Implementation inside method is not completed
        /// </summary>
        /// <returns>
        /// не се пати
        /// </returns>
        /// <para>These operations can be performed on both integers and doubles.</para>

        Task<object> PrepareForParty(Tree selection);

        Task<ContractSummaryResult> Prepare(OperationContext context);
    }

    public class ContractSummaryResult
    {
        public LigDataModel Lig { get; set; }

        public List<string> DebugInformation { get; set; } = new List<string>();

        public cs cs { get; set; }
    }
}