namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Light.Easy.Osf.Domain.ContractSummaryModels;

    public interface IContractSummaryService
    {
        Task<object> Process(OperationContext context, bool sendToLig);

        Task<object> Prepare(OperationContext context);

        Task<Domain.Entities.ContractSummary> Confirm(OperationContextTyped<ConfirmSummaryRequestModel> request);
    }
}