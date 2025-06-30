namespace Light.Easy.Web.Otelo.BusinessLogic.Abstractions
{
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Customer;
    using System.Threading.Tasks;

    public interface IContractCancellationService
    {
        void AddCancellation(ContractCancellation cancellation);

        Task<CustomerContractTerminationCancellation> GetContractTermination(OperationContext operation, AuthToken token);

        Task<CustomerContractDismissalCancellation> GetContractDismissal(OperationContext operation, AuthToken token);

        ContractDismissalDTO DismissContract(OperationContext operation, AuthToken token);

        ContractTerminateDTO TerminateContract(OperationContext operation, AuthToken token);
    }
}
