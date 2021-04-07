namespace Light.Easy.Web.Otelo.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;

    public interface IContractCancellationService
    {
        Task<object> GetCancellation(OperationContext operation);
        Task<bool> SetTerminationCancellation(OperationContext operation);
        Task<bool> SetDismissalCancellation(OperationContext operation);
    }
}
