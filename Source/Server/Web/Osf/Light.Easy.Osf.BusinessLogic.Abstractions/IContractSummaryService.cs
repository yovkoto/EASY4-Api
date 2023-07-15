namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;

    public interface IContractSummaryService
    {
        Task<object> Process(OperationContext context, bool sendToLig);

        Task<object> Prepare(OperationContext context);
    }
}