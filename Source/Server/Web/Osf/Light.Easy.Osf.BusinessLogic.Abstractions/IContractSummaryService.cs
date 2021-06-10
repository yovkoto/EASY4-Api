namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Osf.Domain.DocumentModels;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IContractSummaryService
    {
        Task<object> Process(OperationContext context, bool sendToLig);

        Task<object> Prepare(OperationContext context);
    }
}