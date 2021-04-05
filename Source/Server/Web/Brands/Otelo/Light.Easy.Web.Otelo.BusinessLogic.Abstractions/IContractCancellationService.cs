namespace Light.Easy.Web.Otelo.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;

    public interface IContractCancellationService
    {
        Task<bool> SetCancellation(OperationContext operation);

        Task<object> GetCancellation(OperationContext operation);
    }
}
