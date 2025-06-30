namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Osf.Domain.ContractSummaryModels;
    using System.Threading.Tasks;

    public interface IContractSummaryService
    {
        Task<object> Process(OperationContext context, bool sendToLig);

        Task<object> Prepare(OperationContext context);

        Task<Domain.Entities.ContractSummary> Confirm(OperationContextTyped<ConfirmSummaryRequestModel> request);
    }
}