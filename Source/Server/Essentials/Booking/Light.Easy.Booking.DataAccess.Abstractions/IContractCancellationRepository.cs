namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using System.Threading.Tasks;

    public interface IContractCancellationRepository : IReadWriteRepository<ContractCancellation, string>
    {
        Task<Contract> GethContract(string customerId, string contractId);
    }
}